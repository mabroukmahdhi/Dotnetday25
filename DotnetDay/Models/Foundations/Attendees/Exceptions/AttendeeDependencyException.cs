// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Xeptions;

namespace DotnetDay.Models.Foundations.Attendees.Exceptions
{
    public class AttendeeDependencyException : Xeption
    {
        public AttendeeDependencyException(Xeption innerException) :
            base(message: "Attendee dependency error occurred, contact support.", innerException)
        { }
    }
}