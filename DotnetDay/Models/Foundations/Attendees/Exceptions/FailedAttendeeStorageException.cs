// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Attendees.Exceptions
{
    public class FailedAttendeeStorageException : Xeption
    {
        public FailedAttendeeStorageException(Exception innerException)
            : base(message: "Failed attendee storage error occurred, contact support.", innerException)
        { }
    }
}