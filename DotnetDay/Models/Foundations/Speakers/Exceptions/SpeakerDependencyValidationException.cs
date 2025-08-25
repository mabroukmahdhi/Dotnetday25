// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class SpeakerDependencyValidationException : Xeption
    {
        public SpeakerDependencyValidationException(Xeption innerException)
            : base(message: "Speaker dependency validation occurred, please try again.", innerException)
        { }
    }
}