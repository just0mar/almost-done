import 'dart:async';
import 'dart:convert';

import 'package:flutter/foundation.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:http/http.dart' as http;

import '../config/app_config.dart';

class _CacheEntry {
  final dynamic data;
  final DateTime expiry;
  _CacheEntry(this.data, this.expiry);
}

class ApiClient {
  ApiClient._();
  static final ApiClient instance = ApiClient._();

  final http.Client _client = http.Client();
  final FlutterSecureStorage _storage = const FlutterSecureStorage();
  static const Duration _requestTimeout = Duration(seconds: 8);
  bool _refreshing = false;
  final List<Completer<void>> _waiters = [];
  final Map<String, _CacheEntry> _getCache = {};

  Future<String?> get accessToken =>
      _storage.read(key: AppConfig.accessTokenKey);

  Future<String?> getFreshAccessToken({
    Duration refreshWindow = const Duration(minutes: 1),
  }) async {
    final token = await accessToken;
    if (token == null || token.isEmpty) return token;
    if (_isJwtExpiringSoon(token, refreshWindow) && await _tryRefresh()) {
      return accessToken;
    }
    return token;
  }

  Future<String?> getRefreshToken() =>
      _storage.read(key: AppConfig.refreshTokenKey);

  Future<String?> getUser() => _storage.read(key: AppConfig.userKey);

  Future<void> saveUser(String json) =>
      _storage.write(key: AppConfig.userKey, value: json);

  Future<void> saveTokens({
    required String accessToken,
    required String refreshToken,
  }) async {
    await _storage.write(key: AppConfig.accessTokenKey, value: accessToken);
    await _storage.write(key: AppConfig.refreshTokenKey, value: refreshToken);
  }

  Future<void> saveActiveTeam(String teamId) =>
      _storage.write(key: AppConfig.activeTeamKey, value: teamId);

  Future<String?> getActiveTeam() =>
      _storage.read(key: AppConfig.activeTeamKey);

  Future<void> saveActiveClub(String clubId) =>
      _storage.write(key: AppConfig.activeClubKey, value: clubId);

  Future<String?> getActiveClub() =>
      _storage.read(key: AppConfig.activeClubKey);

  Future<void> clearSession() async {
    await _storage.delete(key: AppConfig.accessTokenKey);
    await _storage.delete(key: AppConfig.refreshTokenKey);
    await _storage.delete(key: AppConfig.userKey);
    await _storage.delete(key: AppConfig.activeTeamKey);
    await _storage.delete(key: AppConfig.activeClubKey);
  }

  Future<dynamic> get(
    String path, {
    Map<String, String>? queryParams,
    bool useCache = false,
    Duration cacheDuration = const Duration(minutes: 5),
  }) async {
    final uriStr = _uri(path, queryParams).toString();
    if (useCache) {
      final cached = _getCache[uriStr];
      if (cached != null && DateTime.now().isBefore(cached.expiry)) {
        return cached.data;
      }
    }

    var response = await _sendWithRediscovery(
      () async =>
          _client.get(_uri(path, queryParams), headers: await _headers()),
    );
    if (response.statusCode == 401 && await _tryRefresh()) {
      response = await _sendWithRediscovery(
        () async =>
            _client.get(_uri(path, queryParams), headers: await _headers()),
      );
    }
    final data = _handle(response);
    if (useCache) {
      _getCache[uriStr] = _CacheEntry(data, DateTime.now().add(cacheDuration));
    }
    return data;
  }
  
  void invalidateCache(String path) {
    final prefix = _uri(path).toString();
    _getCache.removeWhere((key, _) => key.startsWith(prefix));
  }

  /// POST using an explicitly supplied bearer token instead of the stored one.
  /// Used for endpoints that require a temporary JWT (e.g. complete-google-profile).
  Future<dynamic> postWithBearer(
    String path,
    String token, {
    Object? body,
  }) async {
    final encoded = body == null ? null : jsonEncode(body);
    final response = await _sendWithRediscovery(
      () async => _client.post(
        _uri(path),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: encoded,
      ),
    );
    return _handle(response);
  }

  Future<dynamic> post(String path, {Object? body}) async {
    final encoded = body == null ? null : jsonEncode(body);
    var response = await _sendWithRediscovery(
      () async =>
          _client.post(_uri(path), headers: await _headers(), body: encoded),
    );
    if (response.statusCode == 401 && await _tryRefresh()) {
      response = await _sendWithRediscovery(
        () async =>
            _client.post(_uri(path), headers: await _headers(), body: encoded),
      );
    }
    return _handle(response);
  }

  Future<dynamic> put(String path, {Object? body}) async {
    final encoded = body == null ? null : jsonEncode(body);
    var response = await _sendWithRediscovery(
      () async =>
          _client.put(_uri(path), headers: await _headers(), body: encoded),
    );
    if (response.statusCode == 401 && await _tryRefresh()) {
      response = await _sendWithRediscovery(
        () async =>
            _client.put(_uri(path), headers: await _headers(), body: encoded),
      );
    }
    return _handle(response);
  }

  Future<dynamic> patch(String path, {Object? body}) async {
    final encoded = body == null ? null : jsonEncode(body);
    var response = await _sendWithRediscovery(
      () async =>
          _client.patch(_uri(path), headers: await _headers(), body: encoded),
    );
    if (response.statusCode == 401 && await _tryRefresh()) {
      response = await _sendWithRediscovery(
        () async =>
            _client.patch(_uri(path), headers: await _headers(), body: encoded),
      );
    }
    return _handle(response);
  }

  Future<dynamic> delete(String path) async {
    var response = await _sendWithRediscovery(
      () async => _client.delete(_uri(path), headers: await _headers()),
    );
    if (response.statusCode == 401 && await _tryRefresh()) {
      response = await _sendWithRediscovery(
        () async => _client.delete(_uri(path), headers: await _headers()),
      );
    }
    return _handle(response);
  }

  Future<dynamic> uploadFile(
    String path, {
    required String fileField,
    required String filePath,
    required String fileName,
    Map<String, String>? fields,
  }) async {
    final request = http.MultipartRequest('POST', _uri(path));
    final token = await getFreshAccessToken();
    if (token != null) request.headers['Authorization'] = 'Bearer $token';
    if (fields != null) request.fields.addAll(fields);
    request.files.add(
      await http.MultipartFile.fromPath(
        fileField,
        filePath,
        filename: fileName,
      ),
    );
    var streamed = await _client.send(request);
    var response = await http.Response.fromStream(streamed);
    if (response.statusCode == 401 && await _tryRefresh()) {
      final retry = http.MultipartRequest('POST', _uri(path));
      final token = await getFreshAccessToken();
      if (token != null) retry.headers['Authorization'] = 'Bearer $token';
      if (fields != null) retry.fields.addAll(fields);
      retry.files.add(
        await http.MultipartFile.fromPath(
          fileField,
          filePath,
          filename: fileName,
        ),
      );
      streamed = await _client.send(retry);
      response = await http.Response.fromStream(streamed);
    }
    return _handle(response);
  }

  Future<dynamic> uploadPutFile(
    String path, {
    required String fileField,
    required String filePath,
    required String fileName,
    Map<String, String>? fields,
  }) async {
    final request = http.MultipartRequest('PUT', _uri(path));
    final token = await getFreshAccessToken();
    if (token != null) request.headers['Authorization'] = 'Bearer $token';
    if (fields != null) request.fields.addAll(fields);
    request.files.add(
      await http.MultipartFile.fromPath(
        fileField,
        filePath,
        filename: fileName,
      ),
    );
    var streamed = await _client.send(request);
    var response = await http.Response.fromStream(streamed);
    if (response.statusCode == 401 && await _tryRefresh()) {
      final retry = http.MultipartRequest('PUT', _uri(path));
      final token = await getFreshAccessToken();
      if (token != null) retry.headers['Authorization'] = 'Bearer $token';
      if (fields != null) retry.fields.addAll(fields);
      retry.files.add(
        await http.MultipartFile.fromPath(
          fileField,
          filePath,
          filename: fileName,
        ),
      );
      streamed = await _client.send(retry);
      response = await http.Response.fromStream(streamed);
    }
    return _handle(response);
  }

  /// GET a file endpoint and return the raw response (bytes + headers).
  /// Useful for downloading documents that need auth headers.
  Future<http.Response> getFile(String path) async {
    final hdrs = await _headers();
    hdrs.remove('Content-Type'); // not needed for file download
    var response = await _sendWithRediscovery(
      () async => _client.get(_uri(path), headers: hdrs),
    );
    if (response.statusCode == 401 && await _tryRefresh()) {
      final refreshedHdrs = await _headers();
      refreshedHdrs.remove('Content-Type');
      response = await _sendWithRediscovery(
        () async => _client.get(_uri(path), headers: refreshedHdrs),
      );
    }
    if (response.statusCode < 200 || response.statusCode >= 300) {
      throw ApiException(response.statusCode, 'Failed to download file.');
    }
    return response;
  }

  static String? resolveUrl(String? path) {
    if (path == null || path.isEmpty) return null;
    if (path.startsWith('http')) return path;
    return '${AppConfig.baseUrl}$path';
  }

  Future<Map<String, String>> _headers() async {
    final token = await getFreshAccessToken();
    return {
      'Content-Type': 'application/json',
      if (token != null) 'Authorization': 'Bearer $token',
    };
  }

  Uri _uri(String path, [Map<String, String>? queryParams]) {
    final base = Uri.parse(AppConfig.baseUrl);
    return base.replace(
      path: path.startsWith('/') ? path : '/$path',
      queryParameters: queryParams,
    );
  }

  Future<http.Response> _sendWithRediscovery(
    Future<http.Response> Function() send,
  ) async {
    try {
      return await send().timeout(_requestTimeout);
    } catch (error) {
      if (!await _canRecoverFromNetworkFailure(error)) rethrow;
      return send().timeout(_requestTimeout);
    }
  }

  Future<bool> _canRecoverFromNetworkFailure(Object error) async {
    final text = error.toString();
    final isNetworkFailure =
        error is TimeoutException ||
        error is http.ClientException ||
        text.contains('SocketException') ||
        text.contains('Connection refused') ||
        text.contains('Network is unreachable') ||
        text.contains('Connection closed');
    if (!isNetworkFailure) return false;

    final previousUrl = AppConfig.baseUrl;
    final changed = await AppConfig.rediscover();
    return changed && AppConfig.baseUrl != previousUrl;
  }

  dynamic _handle(http.Response response) {
    if (response.statusCode >= 200 && response.statusCode < 300) {
      if (response.body.isEmpty) return null;
      return jsonDecode(response.body);
    }

    var message = 'Request failed with status ${response.statusCode}';
    try {
      final body = jsonDecode(response.body);
      if (body is Map<String, dynamic>) {
        message = (body['error'] ?? body['message'] ?? body['title'] ?? message)
           .toString();
      }
      throw ApiException(response.statusCode, message);
    } catch (_) {
      throw ApiException(response.statusCode, 'Request failed.');
    }
  }

  Future<bool> _tryRefresh() async {
    if (_refreshing) {
      final completer = Completer<void>();
      _waiters.add(completer);
      await completer.future;
      return (await accessToken) != null;
    }

    _refreshing = true;
    try {
      final refreshToken = await getRefreshToken();
      if (refreshToken == null || refreshToken.isEmpty) return false;
      final response = await _client.post(
        _uri('/auth/refresh'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'refreshToken': refreshToken}),
      );
      if (response.statusCode != 200) {
        await clearSession();
        return false;
      }
      final json = jsonDecode(response.body) as Map<String, dynamic>;
      await saveTokens(
        accessToken: json['accessToken'].toString(),
        refreshToken: (json['refreshToken'] ?? refreshToken).toString(),
      );
      for (final waiter in _waiters) {
        waiter.complete();
      }
      return true;
    } catch (e) {
      debugPrint('Token refresh failed: $e');
      await clearSession();
      return false;
    } finally {
      for (final waiter in _waiters.where((w) => !w.isCompleted)) {
        waiter.complete();
      }
      _waiters.clear();
      _refreshing = false;
    }
  }

  bool _isJwtExpiringSoon(String token, Duration refreshWindow) {
    try {
      final parts = token.split('.');
      if (parts.length != 3) return false;
      final payload = utf8.decode(
        base64Url.decode(base64Url.normalize(parts[1])),
      );
      final json = jsonDecode(payload);
      if (json is! Map<String, dynamic>) return false;
      final exp = json['exp'];
      final seconds = exp is int ? exp : int.tryParse(exp?.toString() ?? '');
      if (seconds == null) return false;
      final expiresAt = DateTime.fromMillisecondsSinceEpoch(
        seconds * 1000,
        isUtc: true,
      );
      return DateTime.now().toUtc().add(refreshWindow).isAfter(expiresAt);
    } catch (_) {
      return false;
    }
  }
}

class ApiException implements Exception {
  final int statusCode;
  final String message;

  const ApiException(this.statusCode, this.message);

  bool get isUnauthorized => statusCode == 401;
  bool get isForbidden => statusCode == 403;
  bool get isNotFound => statusCode == 404;

  /// A short, human-readable version of this error — safe to show directly
  /// in the UI. Never includes the "ApiException(...)" wrapper.
  String get userMessage => friendlyErrorText(this);

  @override
  String toString() => 'ApiException($statusCode): $message';
}

/// Converts any thrown [error] into a short, user-friendly message suitable for
/// display in a SnackBar or dialog.
///
/// This is the app's single place for turning technical errors (API failures,
/// dropped connections, timeouts) into language a user can understand. It never
/// exposes raw "ApiException(...)" or "Exception:" text. Pass an optional
/// [fallback] to customise the generic message for a given screen, e.g.
/// `friendlyErrorText(e, fallback: 'Could not update your profile.')`.
String friendlyErrorText(Object error, {String? fallback}) {
  final String defaultMsg =
      fallback ?? 'Something went wrong. Please try again.';

  if (error is ApiException) {
    switch (error.statusCode) {
      case 401:
        return 'Your session has expired. Please sign in again.';
      case 403:
        return "You don't have permission to do that.";
      case 404:
        return "We couldn't find what you were looking for.";
      case 408:
        return 'The request timed out. Please try again.';
      case 429:
        return "You're doing that a bit too fast. Please wait a moment and try again.";
      case 500:
      case 502:
      case 503:
      case 504:
        return 'Our servers are having a moment. Please try again shortly.';
    }
    final String msg = error.message.trim();
    // The server already returns readable validation messages (e.g.
    // "This username is already taken."). Surface those as-is, but fall back
    // to the friendly default for generic / empty / status-only messages.
    if (msg.isEmpty || msg.startsWith('Request failed with status')) {
      return defaultMsg;
    }
    return msg;
  }

  if (error is TimeoutException) {
    return 'The request timed out. Please try again.';
  }

  final String text = error.toString();
  if (text.contains('SocketException') ||
      text.contains('Failed host lookup') ||
      text.contains('Connection refused') ||
      text.contains('Network is unreachable') ||
      text.contains('Connection closed')) {
    return 'No internet connection. Check your network and try again.';
  }
  if (text.contains('TimeoutException')) {
    return 'The request timed out. Please try again.';
  }

  return defaultMsg;
}
