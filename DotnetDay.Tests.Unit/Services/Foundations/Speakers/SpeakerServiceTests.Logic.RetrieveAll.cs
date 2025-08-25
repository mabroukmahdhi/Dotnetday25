// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System.Linq;
using DotnetDay.Models.Foundations.Speakers;
using FluentAssertions;
using Moq;

namespace DotnetDay.Tests.Unit.Services.Foundations.Speakers
{
    public partial class SpeakerServiceTests
    {
        [Fact]
        public void ShouldReturnSpeakers()
        {
            // given
            IQueryable<Speaker> randomSpeakers = CreateRandomSpeakers();
            IQueryable<Speaker> storageSpeakers = randomSpeakers;
            IQueryable<Speaker> expectedSpeakers = storageSpeakers;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectAllSpeakers())
                    .Returns(storageSpeakers);

            // when
            IQueryable<Speaker> actualSpeakers =
                this.speakerService.RetrieveAllSpeakers();

            // then
            actualSpeakers.Should().BeEquivalentTo(expectedSpeakers);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAllSpeakers(),
                    Times.Once);

            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}