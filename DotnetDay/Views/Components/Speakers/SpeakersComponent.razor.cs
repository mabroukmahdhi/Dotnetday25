// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DotnetDay.Models.Views.Speakers;
using DotnetDay.Services.Views.SpeakerViews;
using Microsoft.AspNetCore.Components;

namespace DotnetDay.Views.Components.Speakers
{
    public partial class SpeakersComponent : ComponentBase
    {
        [Inject]
        public ISpeakerViewService SpeakerViewService { get; set; }

        protected List<SpeakerView> speakerViews = [];
        private SpeakerView selectedSpeakerView;
        private string speakerName;

        protected async override Task OnInitializedAsync() =>
            await LoadSpeakerViewsAsync();

        private async ValueTask LoadSpeakerViewsAsync()
        {
            this.speakerViews =
                await this.SpeakerViewService
                    .RetrieveAllSpeakerViewsAsync();

            this.speakerViews ??= [];
            this.speakerName = string.Empty;

            await InvokeAsync(StateHasChanged);
        }

        private async ValueTask AddSpeakerAsync()
        {
            if (string.IsNullOrWhiteSpace(this.speakerName))
            {
                return;
            }

            if (this.selectedSpeakerView is null)
            {

                var newSpeaker = new SpeakerView
                {
                    Id = Guid.NewGuid(),
                    FullName = this.speakerName
                };

                _ = await this.SpeakerViewService
                    .AddSpeakerViewAsync(newSpeaker);
            }
            else
            {
                this.selectedSpeakerView.FullName = this.speakerName;

                _ = await this.SpeakerViewService
                    .ModifySpeakerViewAsync(this.selectedSpeakerView);

                this.selectedSpeakerView = null;
                this.speakerName = string.Empty;
            }

            await LoadSpeakerViewsAsync();
        }

        private async ValueTask EditSpeakerViewAsync(SpeakerView speakerView)
        {
            if (speakerView is null)
            {
                return;
            }

            this.selectedSpeakerView = speakerView;
            this.speakerName = speakerView.FullName;

            await InvokeAsync(StateHasChanged);
        }

        private async ValueTask DeleteSpeakerAsync(Guid speakerId)
        {
            _ = await this.SpeakerViewService
                .RemoveSpeakerByIdAsync(speakerId);

            await LoadSpeakerViewsAsync();
        }

        private static string GetRandomAvatarUrl()
        {
            int random = new Random().Next(1, 9);
            return $"https://storage.googleapis.com/uxpilot-auth.appspot.com/avatars/avatar-{random}.jpg";
        }

        private string GetButtonText()
        {
            return this.selectedSpeakerView is null
            ? "Add Speaker"
            : "Update Speaker";
        }

        private string GetButtonIconClass()
        {
            return this.selectedSpeakerView is null
            ? "fa-solid fa-plus"
            : "fa-solid fa-edit";
        }
    }
}