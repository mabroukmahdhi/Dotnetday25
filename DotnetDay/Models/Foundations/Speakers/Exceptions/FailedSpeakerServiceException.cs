using System;
using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class FailedSpeakerServiceException : Xeption
    {
        public FailedSpeakerServiceException(Exception innerException)
            : base(message: "Failed speaker service occurred, please contact support", innerException)
        { }
    }
}