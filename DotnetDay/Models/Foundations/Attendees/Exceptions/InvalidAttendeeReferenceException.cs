// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Attendees.Exceptions
{
    public class InvalidAttendeeReferenceException : Xeption
    {
        public InvalidAttendeeReferenceException(Exception innerException)
            : base(message: "Invalid attendee reference error occurred.", innerException) { }
    }
}