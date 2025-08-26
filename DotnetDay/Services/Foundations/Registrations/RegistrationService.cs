// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using AutoInject.Attributes.SingletonAttributes;
using DotnetDay.Models.Foundations.Attendees;

namespace DotnetDay.Services.Foundations.Registrations
{
    [Singleton]
    public sealed class RegistrationService
    {
        public event Action<Attendee> RegistrationAdded;

        public void NotifyAttendeeAdded(Attendee attendee) =>
            RegistrationAdded?.Invoke(attendee);
    }
}
