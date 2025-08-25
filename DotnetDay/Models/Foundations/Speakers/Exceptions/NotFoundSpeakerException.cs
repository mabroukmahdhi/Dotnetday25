// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class NotFoundSpeakerException : Xeption
    {
        public NotFoundSpeakerException(Guid speakerId)
            : base(message: $"Couldn't find speaker with speakerId: {speakerId}.")
        { }
    }
}