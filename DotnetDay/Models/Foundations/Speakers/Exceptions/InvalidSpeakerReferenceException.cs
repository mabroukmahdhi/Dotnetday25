// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class InvalidSpeakerReferenceException : Xeption
    {
        public InvalidSpeakerReferenceException(Exception innerException)
            : base(message: "Invalid speaker reference error occurred.", innerException) { }
    }
}