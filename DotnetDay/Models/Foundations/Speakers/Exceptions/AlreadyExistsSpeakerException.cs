// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class AlreadyExistsSpeakerException : Xeption
    {
        public AlreadyExistsSpeakerException(Exception innerException)
            : base(message: "Speaker with the same Id already exists.", innerException)
        { }
    }
}