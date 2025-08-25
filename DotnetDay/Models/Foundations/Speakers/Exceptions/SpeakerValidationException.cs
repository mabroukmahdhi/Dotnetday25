// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class SpeakerValidationException : Xeption
    {
        public SpeakerValidationException(Xeption innerException)
            : base(message: "Speaker validation errors occurred, please try again.",
                  innerException)
        { }
    }
}