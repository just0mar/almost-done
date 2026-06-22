import 'dart:async';
import 'dart:convert';
import 'dart:io';

import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class ApiDiscoveryService {
  const ApiDiscoveryService._();

  static const Duration _preferredTimeout = Duration(seconds: 2);
  static const Duration _probeTimeout = Duration(milliseconds: 450);
  static const int _batchSize = 32;

  static Future<String?> discover({
    required String preferredBaseUrl,
    required int port,
  }) async {
    final normalizedPreferred = _normalizeBaseUrl(preferredBaseUrl);
    if (await _isBackend(normalizedPreferred, timeout: _preferredTimeout)) {
      return normalizedPreferred;
    }

    final candidates = await _candidateBaseUrls(port);
    for (var index = 0; index < candidates.length; index += _batchSize) {
      final batch = candidates
          .skip(index)
          .take(_batchSize)
          .where((url) => url != normalizedPreferred)
          .toList(growable: false);
      final discoveredUrl = await _firstBackendInBatch(batch);
      if (discoveredUrl != null) return discoveredUrl;
    }

    return null;
  }

  static Future<String?> _firstBackendInBatch(List<String> baseUrls) async {
    if (baseUrls.isEmpty) return null;

    final results = await Future.wait(
      baseUrls.map((url) async {
        final ok = await _isBackend(url, timeout: _probeTimeout);
        return ok ? url : null;
      }),
    );

    for (final result in results) {
      if (result != null) return result;
    }
    return null;
  }

  static Future<List<String>> _candidateBaseUrls(int port) async {
    final candidates = <String>{};

    // Fast paths for common local-development cases.
    candidates.add('http://10.0.2.2:$port');
    candidates.add('http://127.0.0.1:$port');

    final prefixes = <String>{};
    try {
      final interfaces = await NetworkInterface.list(
        type: InternetAddressType.IPv4,
        includeLoopback: false,
      );
      for (final interface in interfaces) {
        for (final address in interface.addresses) {
          final parts = address.address.split('.');
          if (parts.length != 4) continue;
          if (parts[0] == '169' && parts[1] == '254') continue;
          prefixes.add('${parts[0]}.${parts[1]}.${parts[2]}');
        }
      }
    } catch (error) {
      debugPrint('Could not inspect local network interfaces: $error');
    }

    for (final prefix in prefixes) {
      for (var host = 1; host <= 254; host++) {
        candidates.add('http://$prefix.$host:$port');
      }
    }

    return candidates.toList(growable: false);
  }

  static Future<bool> _isBackend(
    String baseUrl, {
    required Duration timeout,
  }) async {
    final uri = Uri.parse('$baseUrl/api/health');
    try {
      final response = await http.get(uri).timeout(timeout);
      if (response.statusCode != 200) return false;

      final body = jsonDecode(response.body);
      if (body is! Map<String, dynamic>) return false;
      return body['service'] == 'SportsPlatform.Auth' &&
          body['status'] == 'running';
    } catch (_) {
      return false;
    }
  }

  static String _normalizeBaseUrl(String baseUrl) {
    final trimmed = baseUrl.trim();
    if (trimmed.endsWith('/')) return trimmed.substring(0, trimmed.length - 1);
    return trimmed;
  }
}
