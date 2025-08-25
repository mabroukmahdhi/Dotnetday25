// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using AutoInject.Attributes.TransientAttributes;
using Standard.AI.OpenAI.Clients.OpenAIs;
using Standard.AI.OpenAI.Models.Services.Foundations.ChatCompletions;

namespace DotnetDay.Brokers.Openais
{
    [Transient(typeof(IOpenAiBroker))]
    internal class OpenAiBroker : IOpenAiBroker
    {
        private readonly IOpenAIClient openAIClient;

        public OpenAiBroker(IOpenAIClient openAIClient) =>
            this.openAIClient = openAIClient;

        public async ValueTask<string> GetChatCompletionAsync(string prompt, int maxTokens = 500)
        {
            var modelCompletion =
                CreateModelCompletion(prompt, maxTokens);

            ChatCompletion resultChatCompletion =
              await openAIClient.ChatCompletions.SendChatCompletionAsync(
                  modelCompletion);

            return resultChatCompletion.Response.Choices[0].Message.Content.Trim('`');
        }

        private static ChatCompletion CreateModelCompletion(string prompt, int maxTokens = 500)
        {
            return new ChatCompletion
            {
                Request = new ChatCompletionRequest
                {
                    Model = "gpt-5",

                    Messages = new ChatCompletionMessage[]
                    {
                        new ChatCompletionMessage
                        {
                           Content = prompt,
                            Role = "Event Manager",
                        }
                    },

                    MaxTokens = maxTokens
                }
            };
        }
    }
}
