using System;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using DotnetDay.Models.Foundations.Speakers;
using Xunit;

namespace DotnetDay.Tests.Unit.Services.Foundations.Speakers
{
    public partial class SpeakerServiceTests
    {
        [Fact]
        public async Task ShouldRemoveSpeakerByIdAsync()
        {
            // given
            Guid randomId = Guid.NewGuid();
            Guid inputSpeakerId = randomId;
            Speaker randomSpeaker = CreateRandomSpeaker();
            Speaker storageSpeaker = randomSpeaker;
            Speaker expectedInputSpeaker = storageSpeaker;
            Speaker deletedSpeaker = expectedInputSpeaker;
            Speaker expectedSpeaker = deletedSpeaker.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSpeakerByIdAsync(inputSpeakerId))
                    .ReturnsAsync(storageSpeaker);

            this.storageBrokerMock.Setup(broker =>
                broker.DeleteSpeakerAsync(expectedInputSpeaker))
                    .ReturnsAsync(deletedSpeaker);

            // when
            Speaker actualSpeaker = await this.speakerService
                .RemoveSpeakerByIdAsync(inputSpeakerId);

            // then
            actualSpeaker.Should().BeEquivalentTo(expectedSpeaker);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSpeakerByIdAsync(inputSpeakerId),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.DeleteSpeakerAsync(expectedInputSpeaker),
                    Times.Once);

            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
        }
    }
}