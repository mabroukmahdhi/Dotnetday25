// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class FailedSpeakerStorageException : Xeption
    {
        public FailedSpeakerStorageException(Exception innerException)
            : base(message: "Failed speaker storage error occurred, contact support.", innerException)
        { }
    }
}