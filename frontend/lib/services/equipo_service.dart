import 'dart:convert';
import 'api_client.dart';

class EquipoAnswer {
  final String projectId;
  final String sessionId;
  final String answer;

  EquipoAnswer({
    required this.projectId,
    required this.sessionId,
    required this.answer,
  });

  factory EquipoAnswer.fromJson(Map<String, dynamic> json) {
    return EquipoAnswer(
      projectId: (json['project_id'] ?? '').toString(),
      sessionId: (json['session_id'] ?? '').toString(),
      answer: (json['answer'] ?? '').toString(),
    );
  }
}

class EquipoService {
  final ApiClient _api = ApiClient.instance;

  Future<EquipoAnswer> ask({
    required String teamId,
    String? clubId,
    required String question,
    String? sessionId,
    String? pdfScope,
  }) async {
    final Map<String, dynamic> body = {
      'teamId': teamId,
      'question': question,
    };

    if (clubId != null) {
      body['clubId'] = clubId;
    }
    if (sessionId != null) {
      body['sessionId'] = sessionId;
    }
    if (pdfScope != null) {
      body['pdfScope'] = pdfScope;
    }

    final response = await _api.post('/chatbot/ask', body: body);

    return EquipoAnswer.fromJson(Map<String, dynamic>.from(response as Map));
  }
}
