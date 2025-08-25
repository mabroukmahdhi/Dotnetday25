// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class LockedSpeakerException : Xeption
    {
        public LockedSpeakerException(Exception innerException)
            : base(message: "Locked speaker record exception, please try again later", innerException)
        {
        }
    }
}