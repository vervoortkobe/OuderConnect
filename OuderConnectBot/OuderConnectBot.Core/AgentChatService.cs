using Microsoft.Agents.AI;
using System.Collections.Concurrent;

namespace CardsBot.Core
{
    public class AgentChatService
    {
        private readonly AIAgent _agent;

        private readonly ConcurrentDictionary<string, Task<AgentSession>> _sessions = new();

        public AgentChatService(AIAgent agent)
        {
            _agent = agent;
        }

        public async Task<string> GetChatResponseAsync(
            string sessionId,
            string userInput)
        {
            var session = await _sessions.GetOrAdd(
                sessionId,
                _ => _agent.CreateSessionAsync().AsTask());

            var response = await _agent.RunAsync(
                userInput,
                session);

            return response.Text;
        }
    }
}