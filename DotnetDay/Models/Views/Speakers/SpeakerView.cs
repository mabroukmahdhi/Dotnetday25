// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;

namespace DotnetDay.Models.Views.Speakers
{
    public class SpeakerView
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }
    }
}
