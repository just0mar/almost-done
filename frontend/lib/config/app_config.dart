import 'package:flutter/foundation.dart';

import '../services/api_discovery_service.dart';

class AppConfig {
  const AppConfig._();

  // Configure the backend at launch time instead of committing a developer's LAN IP.
  //
  // Physical Android device:
  //   flutter run --dart-define=API_BASE_URL=http://YOUR_PC_LAN_IP:5122
  //
  // Android emulator:
  //   flutter run --dart-define=USE_ANDROID_EMULATOR=true
  //
  // Optional split form:
  //   flutter run --dart-define=API_HOST=YOUR_PC_LAN_IP --dart-define=API_PORT=5122
  static const String _configuredBaseUrl = String.fromEnvironment(
    'API_BASE_URL',
  );
  static const String _configuredHost = String.fromEnvironment('API_HOST');
  static const int _configuredPort = int.fromEnvironment(
    'API_PORT',
    defaultValue: 80,
  );
  static const bool _useAndroidEmulator = bool.fromEnvironment(
    'USE_ANDROID_EMULATOR',
    defaultValue: false,
  );
  static const bool _autoDiscoverApi = bool.fromEnvironment(
    'AUTO_DISCOVER_API',
    defaultValue: true,
  );

  static String? _runtimeBaseUrl;

  static String get baseUrl {
    final runtimeUrl = _runtimeBaseUrl;
    if (runtimeUrl != null && runtimeUrl.isNotEmpty) return runtimeUrl;
    return fallbackBaseUrl;
  }

  static String get fallbackBaseUrl {
    final explicitUrl = _configuredBaseUrl.trim();
    if (explicitUrl.isNotEmpty) {
      return explicitUrl.endsWith('/')
          ? explicitUrl.substring(0, explicitUrl.length - 1)
          : explicitUrl;
    }

    final host = _configuredHost.trim().isNotEmpty
        ? _configuredHost.trim()
        : '34.154.188.123';

    final port = _configuredHost.trim().isNotEmpty
        ? _configuredPort
        : (_configuredPort != 80 ? _configuredPort : 5122);

    if (port == 80) return 'http://$host';
    return 'http://$host:$port';
  }

  static Future<void> initialize() async {
    if (!_autoDiscoverApi) return;
    await rediscover();
  }

  static Future<bool> rediscover() async {
    if (!_autoDiscoverApi) return false;

    final previousUrl = _runtimeBaseUrl;
    final discoveredUrl = await ApiDiscoveryService.discover(
      preferredBaseUrl: fallbackBaseUrl,
      port: _configuredPort,
    );
    if (discoveredUrl == null || discoveredUrl == previousUrl) return false;

    _runtimeBaseUrl = discoveredUrl;
    debugPrint('API base URL resolved to $_runtimeBaseUrl');
    return true;
  }

  static const String accessTokenKey = 'eq_access_token';
  static const String refreshTokenKey = 'eq_refresh_token';
  static const String userKey = 'eq_user';
  static const String activeTeamKey = 'eq_active_team';
  static const String activeClubKey = 'eq_active_club';
}
