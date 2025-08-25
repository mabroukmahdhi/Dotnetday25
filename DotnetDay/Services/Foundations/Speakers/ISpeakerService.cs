using System;
using System.Linq;
using System.Threading.Tasks;
using DotnetDay.Models.Foundations.Speakers;

namespace DotnetDay.Services.Foundations.Speakers
{
    public interface ISpeakerService
    {
        ValueTask<Speaker> AddSpeakerAsync(Speaker speaker);
        IQueryable<Speaker> RetrieveAllSpeakers();
        ValueTask<Speaker> RetrieveSpeakerByIdAsync(Guid speakerId);
        ValueTask<Speaker> ModifySpeakerAsync(Speaker speaker);
        ValueTask<Speaker> RemoveSpeakerByIdAsync(Guid speakerId);
    }
}