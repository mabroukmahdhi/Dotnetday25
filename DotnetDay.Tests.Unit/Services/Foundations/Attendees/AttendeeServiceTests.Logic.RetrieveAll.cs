// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System.Linq;
using DotnetDay.Models.Foundations.Attendees;
using FluentAssertions;
using Moq;

namespace DotnetDay.Tests.Unit.Services.Foundations.Attendees
{
    public partial class AttendeeServiceTests
    {
        [Fact]
        public void ShouldReturnAttendees()
        {
            // given
            IQueryable<Attendee> randomAttendees = CreateRandomAttendees();
            IQueryable<Attendee> storageAttendees = randomAttendees;
            IQueryable<Attendee> expectedAttendees = storageAttendees;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectAllAttendees())
                    .Returns(storageAttendees);

            // when
            IQueryable<Attendee> actualAttendees =
                this.attendeeService.RetrieveAllAttendees();

            // then
            actualAttendees.Should().BeEquivalentTo(expectedAttendees);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAllAttendees(),
                    Times.Once);

            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}