// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using DotnetDay.Models.Foundations.Speakers;
using DotnetDay.Models.Foundations.Speakers.Exceptions;

namespace DotnetDay.Services.Foundations.Speakers
{
    public partial class SpeakerService
    {
        private void ValidateSpeakerOnAdd(Speaker speaker)
        {
            ValidateSpeakerIsNotNull(speaker);

            Validate(
                (Rule: IsInvalid(speaker.Id), Parameter: nameof(Speaker.Id)),

                // TODO: Add any other required validation rules

                (Rule: IsInvalid(speaker.CreatedDate), Parameter: nameof(Speaker.CreatedDate)),
                (Rule: IsInvalid(speaker.UpdatedDate), Parameter: nameof(Speaker.UpdatedDate)),

                (Rule: IsNotSame(
                    firstDate: speaker.UpdatedDate,
                    secondDate: speaker.CreatedDate,
                    secondDateName: nameof(Speaker.CreatedDate)),
                Parameter: nameof(Speaker.UpdatedDate)),

                (Rule: IsNotRecent(speaker.CreatedDate), Parameter: nameof(Speaker.CreatedDate)));
        }

        private void ValidateSpeakerOnModify(Speaker speaker)
        {
            ValidateSpeakerIsNotNull(speaker);

            Validate(
                (Rule: IsInvalid(speaker.Id), Parameter: nameof(Speaker.Id)),

                // TODO: Add any other required validation rules

                (Rule: IsInvalid(speaker.CreatedDate), Parameter: nameof(Speaker.CreatedDate)),
                (Rule: IsInvalid(speaker.UpdatedDate), Parameter: nameof(Speaker.UpdatedDate)),

                (Rule: IsSame(
                    firstDate: speaker.UpdatedDate,
                    secondDate: speaker.CreatedDate,
                    secondDateName: nameof(Speaker.CreatedDate)),
                Parameter: nameof(Speaker.UpdatedDate)),

                (Rule: IsNotRecent(speaker.UpdatedDate), Parameter: nameof(speaker.UpdatedDate)));
        }

        public void ValidateSpeakerId(Guid speakerId) =>
            Validate((Rule: IsInvalid(speakerId), Parameter: nameof(Speaker.Id)));

        private static void ValidateStorageSpeaker(Speaker maybeSpeaker, Guid speakerId)
        {
            if (maybeSpeaker is null)
            {
                throw new NotFoundSpeakerException(speakerId);
            }
        }

        private static void ValidateSpeakerIsNotNull(Speaker speaker)
        {
            if (speaker is null)
            {
                throw new NullSpeakerException();
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static dynamic IsInvalid(DateTimeOffset date) => new
        {
            Condition = date == default,
            Message = "Date is required"
        };

        private static dynamic IsSame(
            DateTimeOffset firstDate,
            DateTimeOffset secondDate,
            string secondDateName) => new
            {
                Condition = firstDate == secondDate,
                Message = $"Date is the same as {secondDateName}"
            };

        private static dynamic IsNotSame(
            DateTimeOffset firstDate,
            DateTimeOffset secondDate,
            string secondDateName) => new
            {
                Condition = firstDate != secondDate,
                Message = $"Date is not the same as {secondDateName}"
            };

        private static dynamic IsNotSame(
            Guid firstId,
            Guid secondId,
            string secondIdName) => new
            {
                Condition = firstId != secondId,
                Message = $"Id is not the same as {secondIdName}"
            };

        private dynamic IsNotRecent(DateTimeOffset date) => new
        {
            Condition = IsDateNotRecent(date),
            Message = "Date is not recent"
        };

        private bool IsDateNotRecent(DateTimeOffset date)
        {
            DateTimeOffset currentDateTime =
                this.dateTimeBroker.GetCurrentDateTimeOffset();

            TimeSpan timeDifference = currentDateTime.Subtract(date);
            TimeSpan oneMinute = TimeSpan.FromMinutes(1);

            return timeDifference.Duration() > oneMinute;
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSpeakerException = new InvalidSpeakerException();

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSpeakerException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSpeakerException.ThrowIfContainsErrors();
        }
    }
}