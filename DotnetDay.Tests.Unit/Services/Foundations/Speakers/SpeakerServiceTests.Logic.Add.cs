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
        public async Task ShouldAddSpeakerAsync()
        {
            // given
            DateTimeOffset randomDateTimeOffset =
                GetRandomDateTimeOffset();

            Speaker randomSpeaker = CreateRandomSpeaker(randomDateTimeOffset);
            Speaker inputSpeaker = randomSpeaker;
            Speaker storageSpeaker = inputSpeaker;
            Speaker expectedSpeaker = storageSpeaker.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffset())
                    .Returns(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSpeakerAsync(inputSpeaker))
                    .ReturnsAsync(storageSpeaker);

            // when
            Speaker actualSpeaker = await this.speakerService
                .AddSpeakerAsync(inputSpeaker);

            // then
            actualSpeaker.Should().BeEquivalentTo(expectedSpeaker);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffset(),
                    Times.Once());

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSpeakerAsync(inputSpeaker),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}