// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using AutoInject.Attributes.TransientAttributes;
using DotnetDay.Brokers.DateTimes;
using DotnetDay.Brokers.Loggings;
using DotnetDay.Brokers.Storages;
using DotnetDay.Models.Foundations.Speakers;

namespace DotnetDay.Services.Foundations.Speakers
{
    [Transient(typeof(ISpeakerService))]
    public partial class SpeakerService : ISpeakerService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SpeakerService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Speaker> AddSpeakerAsync(Speaker speaker) =>
            TryCatch(async () =>
            {
                ValidateSpeakerOnAdd(speaker);

                return await this.storageBroker.InsertSpeakerAsync(speaker);
            });

        public IQueryable<Speaker> RetrieveAllSpeakers() =>
            TryCatch(() => this.storageBroker.SelectAllSpeakers());

        public ValueTask<Speaker> RetrieveSpeakerByIdAsync(Guid speakerId) =>
            TryCatch(async () =>
            {
                ValidateSpeakerId(speakerId);

                Speaker maybeSpeaker = await this.storageBroker
                    .SelectSpeakerByIdAsync(speakerId);

                ValidateStorageSpeaker(maybeSpeaker, speakerId);

                return maybeSpeaker;
            });

        public ValueTask<Speaker> ModifySpeakerAsync(Speaker speaker) =>
            TryCatch(async () =>
            {
                ValidateSpeakerOnModify(speaker);

                Speaker maybeSpeaker =
                    await this.storageBroker.SelectSpeakerByIdAsync(speaker.Id);

                ValidateStorageSpeaker(maybeSpeaker, speaker.Id);

                return await this.storageBroker.UpdateSpeakerAsync(speaker);
            });

        public ValueTask<Speaker> RemoveSpeakerByIdAsync(Guid speakerId) =>
            TryCatch(async () =>
            {
                ValidateSpeakerId(speakerId);

                Speaker maybeSpeaker = await this.storageBroker
                    .SelectSpeakerByIdAsync(speakerId);

                ValidateStorageSpeaker(maybeSpeaker, speakerId);

                return await this.storageBroker.DeleteSpeakerAsync(maybeSpeaker);
            });
    }
}