import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChatService, LoopStep } from './chat.service';

interface Turn {
  userMessage: string;
  steps: LoopStep[];
  finalText: string;
  loading: boolean;
  error: string | null;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FormsModule],
  template: `
    <main>
      <h1>Agentic Loop Lifecycle Demo</h1>
      <p class="hint">
        Each turn below shows every iteration of the loop: the request Claude sent,
        the <code>stop_reason</code> it returned, and (if it asked for a tool) what
        the backend ran and fed back before looping again.
      </p>

      <div class="turns">
        @for (turn of turns; track $index) {
          <section class="turn">
            <p class="user">You: {{ turn.userMessage }}</p>

            @for (step of turn.steps; track step.iteration) {
              <div class="step">
                <p class="step-header">
                  Step {{ step.iteration }} &mdash; stop_reason: <code>{{ step.stopReason }}</code>
                </p>

                @if (step.toolCalls.length > 0) {
                  @for (call of step.toolCalls; track call.name) {
                    <p class="tool-call">
                      tool_use &rarr; <strong>{{ call.name }}</strong>({{ call.input }})
                      = <em>{{ call.result }}</em>
                    </p>
                  }
                } @else if (step.finalText) {
                  <p class="final-answer">Claude: {{ step.finalText }}</p>
                }
              </div>
            }

            @if (turn.loading) {
              <p class="loading">Waiting on Claude...</p>
            }
            @if (turn.error) {
              <p class="error">{{ turn.error }}</p>
            }
          </section>
        }
      </div>

      <form (ngSubmit)="sendMessage()">
        <input
          type="text"
          name="message"
          placeholder="Ask something, e.g. What's 42 * 17 + 8? Or the weather in Tokyo?"
          [(ngModel)]="draft"
          [disabled]="sending"
        />
        <button type="submit" [disabled]="sending || !draft.trim()">Send</button>
      </form>
    </main>
  `,
  styles: [`
    main { max-width: 720px; margin: 2rem auto; font-family: system-ui, sans-serif; padding: 0 1rem; }
    .hint { color: #666; font-size: 0.9rem; }
    .turn { border: 1px solid #ddd; border-radius: 8px; padding: 0.75rem 1rem; margin-bottom: 1rem; }
    .user { font-weight: 600; margin: 0 0 0.5rem; }
    .step { border-left: 3px solid #eee; padding-left: 0.75rem; margin: 0.5rem 0; }
    .step-header { margin: 0; font-size: 0.85rem; color: #555; }
    .tool-call { margin: 0.25rem 0; font-size: 0.9rem; }
    .final-answer { margin: 0.25rem 0; }
    .loading { color: #888; font-style: italic; }
    .error { color: #b00020; }
    form { display: flex; gap: 0.5rem; }
    input { flex: 1; padding: 0.5rem; }
    button { padding: 0.5rem 1rem; }
  `],
})
export class AppComponent {
  draft = '';
  sending = false;
  turns: Turn[] = [];

  // Opaque conversation history returned by the backend; round-tripped on every
  // request so the server stays stateless while the loop still sees full context.
  private history: unknown = null;

  constructor(private readonly chat: ChatService) {}

  sendMessage(): void {
    const userMessage = this.draft.trim();
    if (!userMessage || this.sending) {
      return;
    }

    const turn: Turn = { userMessage, steps: [], finalText: '', loading: true, error: null };
    this.turns.push(turn);
    this.draft = '';
    this.sending = true;

    this.chat.send(userMessage, this.history).subscribe({
      next: (response) => {
        turn.steps = response.steps;
        turn.finalText = response.finalText;
        turn.loading = false;
        this.history = response.messages;
        this.sending = false;
      },
      error: (err) => {
        turn.error = `Request failed: ${err.status ?? ''} ${err.message ?? err}`;
        turn.loading = false;
        this.sending = false;
      }
    });
  }
}
