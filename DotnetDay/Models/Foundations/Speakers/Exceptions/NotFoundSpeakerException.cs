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