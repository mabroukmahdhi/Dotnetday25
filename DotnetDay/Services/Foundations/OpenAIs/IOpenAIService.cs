// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System.Threading.Tasks;

namespace DotnetDay.Services.Foundations.OpenAIs
{
    public interface IOpenAIService
    {
        ValueTask<string> RetrieveChatCompletionAsync(string prompt, int maxTokens = 500);
    }
}
