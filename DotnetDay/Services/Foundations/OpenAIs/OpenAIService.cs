// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using AutoInject.Attributes.TransientAttributes;
using DotnetDay.Brokers.Openais;

namespace DotnetDay.Services.Foundations.OpenAIs
{
    [Transient(typeof(IOpenAIService))]
    public class OpenAIService : IOpenAIService
    {
        private readonly IOpenAiBroker openAiBroker;

        public OpenAIService(IOpenAiBroker openAiBroker) =>
            this.openAiBroker = openAiBroker;

        public async ValueTask<string> RetrieveChatCompletionAsync(string prompt, int maxTokens = 500)
        {
            try
            {
                return await this.openAiBroker.GetChatCompletionAsync(prompt, maxTokens);
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }
    }
}
