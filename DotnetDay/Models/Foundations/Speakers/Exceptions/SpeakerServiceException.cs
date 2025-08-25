using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class SpeakerServiceException : Xeption
    {
        public SpeakerServiceException(Exception innerException)
            : base(message: "Speaker service error occurred, contact support.", innerException)
        { }
    }
}