// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System.Threading.Tasks;

namespace DotnetDay.Brokers.Openais
{
    public interface IOpenAiBroker
    {
        ValueTask<string> GetChatCompletionAsync(string prompt, int maxTokens = 500);
    }
}
