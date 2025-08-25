// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using DotnetDay.Models.Foundations.Speakers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotnetDay.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<Speaker> Speakers { get; set; }

        public async ValueTask<Speaker> InsertSpeakerAsync(Speaker speaker) =>
            await InsertAsync(speaker);

        public IQueryable<Speaker> SelectAllSpeakers() =>
            SelectAll<Speaker>();

        public async ValueTask<Speaker> SelectSpeakerByIdAsync(Guid speakerId) =>
            await SelectAsync<Speaker>(speakerId);

        public async ValueTask<Speaker> UpdateSpeakerAsync(Speaker speaker) =>
            await UpdateAsync(speaker);

        public async ValueTask<Speaker> DeleteSpeakerAsync(Speaker speaker) =>
            await DeleteAsync(speaker);

        internal void ConfigureSpeakers(EntityTypeBuilder<Speaker> builder)
        {
            // TO DO: Configure the Speaker entity
        }
    }
}
