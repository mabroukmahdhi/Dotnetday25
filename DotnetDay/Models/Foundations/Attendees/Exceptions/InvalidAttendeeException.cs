// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Xeptions;

namespace DotnetDay.Models.Foundations.Attendees.Exceptions
{
    public class InvalidAttendeeException : Xeption
    {
        public InvalidAttendeeException()
            : base(message: "Invalid attendee. Please correct the errors and try again.")
        { }
    }
}