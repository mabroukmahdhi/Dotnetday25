// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using AutoInject.Attributes.TransientAttributes;
using DotnetDay.Brokers.DateTimes;
using DotnetDay.Models.Foundations.Speakers;
using DotnetDay.Models.Views.Speakers;
using DotnetDay.Services.Foundations.Speakers;

namespace DotnetDay.Services.Views.SpeakerViews
{
    [Transient(typeof(ISpeakerViewService))]
    public partial class SpeakerViewService : ISpeakerViewService
    {
        private readonly ISpeakerService speakerService;
        private readonly IDateTimeBroker dateTimeBroker;

        public SpeakerViewService(
            ISpeakerService speakerService,
            IDateTimeBroker dateTimeBroker)
        {
            this.speakerService = speakerService;
            this.dateTimeBroker = dateTimeBroker;
        }

        public async ValueTask<SpeakerView> AddSpeakerViewAsync(SpeakerView speakerView)
        {
            Speaker speaker = MapToSpeaker(speakerView);

            DateTimeOffset currentDate =
                this.dateTimeBroker.GetCurrentDateTimeOffset();

            speaker.Id = Guid.NewGuid();
            speaker.CreatedDate = currentDate;
            speaker.UpdatedDate = currentDate;

            Speaker addedSpeaker =
                await this.speakerService.AddSpeakerAsync(speaker);

            return MapToSpeakerView(addedSpeaker);
        }

        public async ValueTask<List<SpeakerView>> RetrieveAllSpeakerViews()
        {
            return this.speakerService.RetrieveAllSpeakers()
                .Select(MapToSpeakerView)
                    .ToList();
        }

        public async ValueTask<SpeakerView> ModifySpeakerViewAsync(SpeakerView speakerView)
        {
            Speaker speaker = MapToSpeaker(speakerView);

            speaker.UpdatedDate =
                this.dateTimeBroker.GetCurrentDateTimeOffset();

            Speaker modifiedSpeaker =
                await this.speakerService.ModifySpeakerAsync(speaker);

            return MapToSpeakerView(modifiedSpeaker);
        }

        public async ValueTask<SpeakerView> RemoveSpeakerByIdAsync(Guid speakerViewId)
        {
            Speaker removedSpeaker =
                await this.speakerService.RemoveSpeakerByIdAsync(speakerViewId);

            return MapToSpeakerView(removedSpeaker);
        }

        private static Speaker MapToSpeaker(SpeakerView speakerView)
        {
            return new Speaker
            {
                Id = speakerView.Id,
                FullName = speakerView.FullName,
                CreatedDate = speakerView.CreatedDate,
                UpdatedDate = speakerView.UpdatedDate
            };
        }

        private static SpeakerView MapToSpeakerView(Speaker speaker)
        {
            return new SpeakerView
            {
                Id = speaker.Id,
                FullName = speaker.FullName,
                CreatedDate = speaker.CreatedDate,
                UpdatedDate = speaker.UpdatedDate
            };
        }
    }
}
