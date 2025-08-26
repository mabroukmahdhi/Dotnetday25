// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetDay.Models.Foundations.Attendees;
using DotnetDay.Services.Foundations.Attendees;
using DotnetDay.Services.Foundations.OpenAIs;
using DotnetDay.Services.Foundations.Registrations;
using Microsoft.AspNetCore.Components;

namespace DotnetDay.Views.Components.Attendees
{
    public partial class AttendeesComponent : ComponentBase
    {
        [Inject]
        public IOpenAIService OpenAIService { get; set; }

        [Inject]
        public IAttendeeService AttendeeService { get; set; }

        [Inject]
        public RegistrationService Registrations { get; set; }

        protected List<Attendee> attendees = [];
        private string winnerResult;

        protected override async Task OnInitializedAsync()
        {
            Registrations.RegistrationAdded -= OnRegistrationAdded;
            Registrations.RegistrationAdded += OnRegistrationAdded;

            await LoadAttendeesAsync();
        }

        private async void OnRegistrationAdded(Attendee attendee) =>
            await LoadAttendeesAsync();

        private async ValueTask LoadAttendeesAsync()
        {
            this.attendees = this.AttendeeService
                    .RetrieveAllAttendees()?
                    .ToList() ?? [];

            this.attendees ??= [];

            this.attendees.OrderBy(attendee => attendee.CreatedDate);

            await InvokeAsync(StateHasChanged);
        }

        private async ValueTask SelectWinnerAsync()
        {
            string aiPrompt = $"Select maximum 3 random names from the following list of names: " +
                $"{string.Join(", ", attendees.Select(a => a.FullName))}. " +
                $"Only return the names and place (1st, 2d or 3d) as First name | second name | third name..";

            this.winnerResult = await OpenAIService.RetrieveChatCompletionAsync(aiPrompt);

            await InvokeAsync(StateHasChanged);
        }

        private string[] Winners =>
            this.winnerResult?.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];

        private async ValueTask DeleteAttendeeAsync(Guid speakerId)
        {
            _ = await this.AttendeeService
                .RemoveAttendeeByIdAsync(speakerId);

            await LoadAttendeesAsync();
        }

        private static string GetRandomAvatarUrl()
        {
            int random = new Random().Next(1, 9);
            return $"https://storage.googleapis.com/uxpilot-auth.appspot.com/avatars/avatar-{random}.jpg";
        }
    }
}