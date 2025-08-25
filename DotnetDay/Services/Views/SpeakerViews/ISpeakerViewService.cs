// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DotnetDay.Models.Views.Speakers;

namespace DotnetDay.Services.Views.SpeakerViews
{
    public interface ISpeakerViewService
    {
        ValueTask<SpeakerView> AddSpeakerViewAsync(SpeakerView speakerView);
        ValueTask<List<SpeakerView>> RetrieveAllSpeakerViewsAsync();
        ValueTask<SpeakerView> ModifySpeakerViewAsync(SpeakerView speakerView);
        ValueTask<SpeakerView> RemoveSpeakerByIdAsync(Guid speakerViewId);
    }
}
