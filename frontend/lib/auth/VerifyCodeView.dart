import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import '../core/app_transitions.dart';
import '../core/app_background.dart';
import '../core/animated_button.dart';
import '../core/design_tokens.dart';
import '../navigation/MainNavigation.dart';
import '../session/session_bloc.dart';
import 'auth_bloc.dart';
import 'auth_widgets.dart';

class VerifyCodeView extends StatefulWidget {
  final String email;
  final String password; // if needed to re-login after verification
  
  const VerifyCodeView({super.key, required this.email, this.password = ''});

  @override
  State<VerifyCodeView> createState() => _VerifyCodeViewState();
}

class _VerifyCodeViewState extends State<VerifyCodeView> {
  final _codeCtrl = TextEditingController();
  bool _loading = false;
  bool _resending = false;

  void _verify() {
    final code = _codeCtrl.text.trim();
    if (code.isEmpty) return;
    
    // Dispatch verify event to bloc
    context.read<AuthBloc>().add(VerifyEmailRequested(email: widget.email, code: code));
  }

  void _resend() {
    context.read<AuthBloc>().add(ResendVerificationRequested(email: widget.email));
  }

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    
    return Scaffold(
      body: BlocListener<AuthBloc, AuthState>(
        listener: (ctx, state) {
          if (state is AuthLoading) {
            setState(() { _loading = true; _resending = false; });
          } else if (state is VerificationResendLoading) {
            setState(() { _resending = true; _loading = false; });
          } else {
            setState(() { _loading = false; _resending = false; });
          }

          if (state is Authenticated) {
            ctx.read<SessionBloc>().add(SessionStarted(state.auth));
            Navigator.pushAndRemoveUntil(
              ctx,
              AppFadeRoute(child: MainNavigation(userRole: '', userId: state.userId)),
              (_) => false,
            );
          } else if (state is AuthError) {
            ScaffoldMessenger.of(ctx).showSnackBar(SnackBar(content: Text(state.message)));
          } else if (state is VerificationResent) {
            ScaffoldMessenger.of(ctx).showSnackBar(SnackBar(content: Text(state.message)));
          }
        },
        child: AppBackground(
          child: SafeArea(
            child: Padding(
              padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 24),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    children: [
                      IconButton(
                        icon: Icon(Icons.arrow_back, color: isDark ? Colors.white : Colors.black),
                        onPressed: () => Navigator.pop(context),
                      ),
                      const SizedBox(width: 4),
                      Text(
                        "Verify Email",
                        style: TextStyle(
                          fontFamily: 'Facon',
                          fontSize: 26,
                          fontWeight: FontWeight.bold,
                          color: isDark ? Colors.white : Colors.black,
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 16),
                  Text(
                    "We've sent a 6-digit code to ${widget.email}. Enter it below to verify your account.",
                    style: TextStyle(
                      color: isDark ? Colors.white70 : Colors.black87,
                      fontSize: 16,
                    ),
                  ),
                  const SizedBox(height: 32),
                  TextField(
                    controller: _codeCtrl,
                    keyboardType: TextInputType.number,
                    maxLength: 6,
                    textAlign: TextAlign.center,
                    style: TextStyle(
                      fontSize: 24,
                      letterSpacing: 8,
                      fontWeight: FontWeight.bold,
                      color: isDark ? Colors.white : Colors.black,
                    ),
                    decoration: InputDecoration(
                      filled: true,
                      fillColor: isDark ? const Color(0xFF1B3A2D) : Colors.white,
                      border: OutlineInputBorder(borderRadius: BorderRadius.circular(16)),
                    ),
                  ),
                  const SizedBox(height: 24),
                  AnimatedButton.primary(
                    child: ElevatedButton(
                      style: ElevatedButton.styleFrom(
                        backgroundColor: Colors.green,
                        minimumSize: const Size(double.infinity, 52),
                        elevation: 0,
                      ),
                      onPressed: _loading ? null : _verify,
                      child: _loading
                          ? const SizedBox(width: 22, height: 22, child: CircularProgressIndicator(color: Colors.white, strokeWidth: 2.5))
                          : const Text("Verify", style: TextStyle(fontSize: 16, color: Colors.white, fontWeight: FontWeight.bold)),
                    ),
                  ),
                  const SizedBox(height: 16),
                  Center(
                    child: TextButton(
                      onPressed: _resending ? null : _resend,
                      child: _resending
                          ? const SizedBox(width: 16, height: 16, child: CircularProgressIndicator(strokeWidth: 2))
                          : Text("Resend Code", style: TextStyle(color: isDark ? Colors.white70 : Colors.black87)),
                    ),
                  )
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }
}
