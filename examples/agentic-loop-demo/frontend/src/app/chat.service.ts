import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

// One tool the backend executed during Step 3 of a given loop iteration.
export interface ToolCall {
  name: string;
  input: string;
  result: string;
}

// One iteration of the agentic loop: a request/response round-trip with Claude.
export interface LoopStep {
  iteration: number;
  stopReason: string;
  toolCalls: ToolCall[];
  finalText: string | null;
}

export interface ChatResponse {
  // Opaque running conversation history -- send this back unchanged on the next turn.
  messages: unknown;
  // The full step-by-step trace for this turn, in order, for display purposes.
  steps: LoopStep[];
  finalText: string;
}

@Injectable({ providedIn: 'root' })
export class ChatService {
  private readonly apiUrl = 'http://localhost:5264/api/chat';

  constructor(private readonly http: HttpClient) {}

  send(userMessage: string, history: unknown): Observable<ChatResponse> {
    return this.http.post<ChatResponse>(this.apiUrl, {
      userMessage,
      messages: history ?? null
    });
  }
}
