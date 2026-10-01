using AskMyBase.Models;

namespace AskMyBase.Services.Ai;

public static class AiClientFactory
{
    public static IAiChatClient Create(AiProviderConfig config)
    {
        if (config.Mode == AiInvocationMode.Cli)
            return new ClaudeCodeCliClient();

        return config.Kind switch
        {
            AiProviderKind.ClaudeCode => new AnthropicClient(),
            _ => new OpenAiCompatibleClient()
        };
    }
}
