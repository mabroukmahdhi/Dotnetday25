// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using DotnetDay.Models.Foundations.Speakers;
using FluentAssertions;
using Force.DeepCloner;
using Moq;

namespace DotnetDay.Tests.Unit.Services.Foundations.Speakers
{
    public partial class SpeakerServiceTests
    {
        [Fact]
        public async Task ShouldModifySpeakerAsync()
        {
            // given
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Speaker randomSpeaker = CreateRandomModifySpeaker(randomDateTimeOffset);
            Speaker inputSpeaker = randomSpeaker;
            Speaker storageSpeaker = inputSpeaker.DeepClone();
            storageSpeaker.UpdatedDate = randomSpeaker.CreatedDate;
            Speaker updatedSpeaker = inputSpeaker;
            Speaker expectedSpeaker = updatedSpeaker.DeepClone();
            Guid speakerId = inputSpeaker.Id;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffset())
                    .Returns(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSpeakerByIdAsync(speakerId))
                    .ReturnsAsync(storageSpeaker);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSpeakerAsync(inputSpeaker))
                    .ReturnsAsync(updatedSpeaker);

            // when
            Speaker actualSpeaker =
                await this.speakerService.ModifySpeakerAsync(inputSpeaker);

            // then
            actualSpeaker.Should().BeEquivalentTo(expectedSpeaker);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffset(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSpeakerByIdAsync(inputSpeaker.Id),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSpeakerAsync(inputSpeaker),
                    Times.Once);

            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
        }
    }
}