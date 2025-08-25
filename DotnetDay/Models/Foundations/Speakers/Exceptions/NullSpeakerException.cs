// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class NullSpeakerException : Xeption
    {
        public NullSpeakerException()
            : base(message: "Speaker is null.")
        { }
    }
}