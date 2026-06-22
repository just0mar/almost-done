import 'package:firebase_core/firebase_core.dart';
import 'package:firebase_messaging/firebase_messaging.dart';
import 'package:flutter/foundation.dart';

class PushNotificationService {
  static final PushNotificationService instance = PushNotificationService._internal();
  PushNotificationService._internal();

  FirebaseMessaging? _messaging;

  Future<void> initialize() async {
    try {
      if (Firebase.apps.isEmpty) {
        // We catch initialization errors here so the app doesn't crash 
        // if the google-services.json or FirebaseOptions are missing.
        // TODO: The user MUST configure Firebase for their project:
        // Run `flutterfire configure` and import firebase_options.dart.
        // await Firebase.initializeApp(options: DefaultFirebaseOptions.currentPlatform);
        debugPrint('PushNotificationService: Firebase not initialized. Run flutterfire configure.');
        return;
      }
      
      _messaging = FirebaseMessaging.instance;

      // Request permission
      final settings = await _messaging!.requestPermission(
        alert: true,
        badge: true,
        sound: true,
      );

      debugPrint('PushNotificationService: User granted permission: ${settings.authorizationStatus}');

      if (settings.authorizationStatus == AuthorizationStatus.authorized) {
        // Get the token for this device
        final token = await _messaging!.getToken();
        debugPrint('PushNotificationService: FCM Token: $token');
        // TODO: Send this token to the backend using ApiClient

        // Handle foreground messages
        FirebaseMessaging.onMessage.listen((RemoteMessage message) {
          debugPrint('PushNotificationService: Got a message whilst in the foreground!');
          debugPrint('Message data: ${message.data}');

          if (message.notification != null) {
            debugPrint('Message also contained a notification: ${message.notification}');
          }
        });

        // Handle background messages
        // FirebaseMessaging.onBackgroundMessage(_firebaseMessagingBackgroundHandler);
      }
    } catch (e) {
      debugPrint('PushNotificationService initialization failed: $e');
    }
  }
}
