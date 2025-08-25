// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class InvalidSpeakerException : Xeption
    {
        public InvalidSpeakerException()
            : base(message: "Invalid speaker. Please correct the errors and try again.")
        { }
    }
}