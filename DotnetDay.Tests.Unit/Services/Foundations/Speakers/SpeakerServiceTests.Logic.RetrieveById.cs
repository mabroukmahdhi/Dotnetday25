// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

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
        public async Task ShouldRetrieveSpeakerByIdAsync()
        {
            // given
            Speaker randomSpeaker = CreateRandomSpeaker();
            Speaker inputSpeaker = randomSpeaker;
            Speaker storageSpeaker = randomSpeaker;
            Speaker expectedSpeaker = storageSpeaker.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSpeakerByIdAsync(inputSpeaker.Id))
                    .ReturnsAsync(storageSpeaker);

            // when
            Speaker actualSpeaker =
                await this.speakerService.RetrieveSpeakerByIdAsync(inputSpeaker.Id);

            // then
            actualSpeaker.Should().BeEquivalentTo(expectedSpeaker);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSpeakerByIdAsync(inputSpeaker.Id),
                    Times.Once);

            this.storageBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}