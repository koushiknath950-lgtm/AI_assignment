import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';

interface ToolCall { toolName: string; inputSummary: string; }
interface Message { role: 'user' | 'assistant'; text: string; toolCalls?: ToolCall[]; }

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  private readonly API = 'http://localhost:5238/api/chat';

  query = '';
  messages: Message[] = [];
  loading = false;
  error = '';
  conversationId: string | null = null;
  devToken: string | null = null;

  constructor(private http: HttpClient) {}

  fetchDevToken() {
    this.http.get<{ token: string }>('http://localhost:5238/api/chat/dev-token').subscribe({
      next: r => {
        this.devToken = r.token;
        this.error = '';
      },
      error: () => this.error = 'Could not fetch dev token — make sure the API is running.'
    });
  }

  send() {
    const text = this.query.trim();
    if (!text || this.loading) return;

    this.messages.push({ role: 'user', text });
    this.query = '';
    this.loading = true;
    this.error = '';

    const headers: Record<string, string> = { 'Content-Type': 'application/json' };
    if (this.devToken) headers['Authorization'] = `Bearer ${this.devToken}`;

    const body: Record<string, unknown> = { message: text };
    if (this.conversationId) body['conversationId'] = this.conversationId;

    this.http.post<{ conversationId: string; answer: string; toolCalls: ToolCall[] }>(
      this.API, body, { headers }
    ).subscribe({
      next: r => {
        this.conversationId = r.conversationId;
        this.messages.push({ role: 'assistant', text: r.answer, toolCalls: r.toolCalls });
        this.loading = false;
      },
      error: e => {
        this.error = e.error?.message ?? e.message ?? 'Request failed.';
        this.loading = false;
      }
    });
  }

  newConversation() {
    this.conversationId = null;
    this.messages = [];
    this.error = '';
  }

  onKey(e: KeyboardEvent) {
    if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); this.send(); }
  }
}
