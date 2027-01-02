using Microsoft.Extensions.AI;
using System.Reflection;

namespace CardsBot.Core.Tools
{
    public class ToolExtensions
    {
        public static IEnumerable<AITool> CreateToolsFrom(object instance) =>
            instance.GetType()
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => !m.IsSpecialName) // skip property getters/setters
                .Select(m => (AITool)AIFunctionFactory.Create(m, instance));
    }
}
