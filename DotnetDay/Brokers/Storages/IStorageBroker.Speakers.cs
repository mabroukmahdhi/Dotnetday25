// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using DotnetDay.Models.Foundations.Speakers;

namespace DotnetDay.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<Speaker> InsertSpeakerAsync(Speaker speaker);
        IQueryable<Speaker> SelectAllSpeakers();
        ValueTask<Speaker> SelectSpeakerByIdAsync(Guid speakerId);
        ValueTask<Speaker> UpdateSpeakerAsync(Speaker speaker);
        ValueTask<Speaker> DeleteSpeakerAsync(Speaker speaker);
    }
}
