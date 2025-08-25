// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class SpeakerDependencyException : Xeption
    {
        public SpeakerDependencyException(Xeption innerException) :
            base(message: "Speaker dependency error occurred, contact support.", innerException)
        { }
    }
}