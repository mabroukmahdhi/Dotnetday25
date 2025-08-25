// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using DotnetDay.Models.Foundations.Attendees;
using FluentAssertions;
using Force.DeepCloner;
using Moq;

namespace DotnetDay.Tests.Unit.Services.Foundations.Attendees
{
    public partial class AttendeeServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAttendeeByIdAsync()
        {
            // given
            Attendee randomAttendee = CreateRandomAttendee();
            Attendee inputAttendee = randomAttendee;
            Attendee storageAttendee = randomAttendee;
            Attendee expectedAttendee = storageAttendee.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectAttendeeByIdAsync(inputAttendee.Id))
                    .ReturnsAsync(storageAttendee);

            // when
            Attendee actualAttendee =
                await this.attendeeService.RetrieveAttendeeByIdAsync(inputAttendee.Id);

            // then
            actualAttendee.Should().BeEquivalentTo(expectedAttendee);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectAttendeeByIdAsync(inputAttendee.Id),
                    Times.Once);

            this.storageBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}