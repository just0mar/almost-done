import 'package:google_sign_in/google_sign_in.dart';

const googleServerClientId =
    '223250655607-milp2eb1ikja9qu17b8d5oqe4iuj59vr.apps.googleusercontent.com';

GoogleSignIn createGoogleSignIn() {
  return GoogleSignIn(
    scopes: ['email', 'profile'],
    serverClientId: googleServerClientId,
  );
}
