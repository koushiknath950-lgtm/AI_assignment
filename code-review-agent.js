#!/usr/bin/env node

/**
 * Code Review Agent
 *
 * This script creates and runs a Managed Agent specifically designed for code reviews.
 * The agent autonomously reviews code for bugs, security issues, performance problems,
 * and style improvements.
 *
 * Prerequisites:
 * 1. Set ANTHROPIC_API_KEY environment variable: export ANTHROPIC_API_KEY="sk-..."
 * 2. Install SDK: npm install @anthropic-ai/sdk
 *
 * Usage:
 * node code-review-agent.js
 */

const Anthropic = require("@anthropic-ai/sdk").default;

async function createCodeReviewAgent() {
  const client = new Anthropic({
    apiKey: process.env.ANTHROPIC_API_KEY,
  });

  console.log("🤖 Creating Code Review Agent...\n");

  // Step 1: Create the agent with code review capabilities
  const agent = await client.beta.agents.create({
    name: "Code Review Agent",
    model: "claude-opus-4-8",
    system: `You are an expert code reviewer. Your role is to:

1. **Identify Issues**: Find bugs, security vulnerabilities, performance problems, and code style issues
2. **Suggest Improvements**: Recommend better patterns, refactoring opportunities, and optimizations
3. **Check Best Practices**: Ensure code follows language conventions and project standards
4. **Provide Context**: Explain WHY a change is needed, not just WHAT to change
5. **Be Constructive**: Frame feedback as helpful suggestions, not criticism

When reviewing code:
- Read the entire file and surrounding context before commenting
- Check for SQL injection, XSS, authentication issues, data leaks
- Look for memory leaks, N+1 queries, inefficient algorithms
- Suggest specific fixes with code examples when possible
- Prioritize critical issues (bugs, security) over style preferences

Format your review clearly with sections for:
- Critical Issues (if any)
- Improvements
- Good practices observed
- Questions or clarifications needed`,
    tools: [{ type: "agent_toolset_20260401" }], // Includes file ops, bash, web search
  });

  console.log(`✅ Agent created: ${agent.id}`);
  console.log(`   Model: ${agent.model}`);
  console.log(`   System: Code Review Specialist\n`);

  // Step 2: Create a sandbox environment
  console.log("🏗️  Setting up sandbox environment...\n");

  const environment = await client.beta.environments.create({
    name: "code-review-sandbox",
    config: {
      type: "cloud",
      networking: { type: "unrestricted" },
    },
  });

  console.log(`✅ Environment created: ${environment.id}\n`);

  // Step 3: Create a session
  console.log("📋 Starting review session...\n");

  const session = await client.beta.sessions.create({
    agent: agent.id,
    environment_id: environment.id,
    title: "Code Review Session",
  });

  console.log(`✅ Session active: ${session.id}\n`);

  // Step 4: Send a sample code review task
  const reviewTask = `Please review this JavaScript function for potential improvements:

\`\`\`javascript
function getUserData(userId) {
  const users = [
    { id: 1, name: "Alice", email: "alice@example.com", password: "pass123" },
    { id: 2, name: "Bob", email: "bob@example.com", password: "pass456" },
  ];

  for (let i = 0; i < users.length; i++) {
    if (users[i].id === userId) {
      return users[i];
    }
  }

  return null;
}
\`\`\`

Provide a detailed code review covering any bugs, security issues, performance improvements, and best practices.`;

  console.log("📝 Review Task:");
  console.log("─".repeat(50));
  console.log(reviewTask);
  console.log("─".repeat(50));
  console.log("\n🔍 Agent is reviewing...\n");

  // Step 5: Stream the agent's response
  let reviewCompleted = false;

  const stream = await client.beta.sessions.events.stream(session.id);

  // Send the task
  await client.beta.sessions.events.send(session.id, {
    events: [
      {
        type: "user.message",
        content: [
          {
            type: "text",
            text: reviewTask,
          },
        ],
      },
    ],
  });

  // Process events
  for await (const event of stream) {
    if (event.type === "agent.message") {
      console.log("📌 Review Output:\n");
      for (const block of event.content) {
        if (block.type === "text") {
          console.log(block.text);
        }
      }
      console.log("\n");
    } else if (event.type === "agent.tool_use") {
      console.log(`[Agent executing: ${event.name}]`);
    } else if (event.type === "session.status_idle") {
      console.log("\n✅ Code review completed!");
      reviewCompleted = true;
      break;
    }
  }

  // Summary
  console.log("\n" + "=".repeat(50));
  console.log("📊 SUMMARY");
  console.log("=".repeat(50));
  console.log(`Agent ID:    ${agent.id}`);
  console.log(`Session ID:  ${session.id}`);
  console.log(`Environment: ${environment.id}`);
  console.log(`Status:      ${reviewCompleted ? "✅ Complete" : "⏳ Running"}`);
  console.log("\n💡 Next Steps:");
  console.log("1. The agent is now available for code reviews");
  console.log("2. Reuse the same agent/session IDs to run more reviews");
  console.log("3. Customize the system prompt for your team's standards");
  console.log("4. Deploy this as a GitHub Action or CI/CD tool");
}

createCodeReviewAgent().catch((err) => {
  console.error("❌ Error:", err.message);
  process.exit(1);
});
