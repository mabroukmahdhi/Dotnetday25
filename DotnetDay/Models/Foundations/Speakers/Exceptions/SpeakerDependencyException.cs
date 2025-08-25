using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class SpeakerDependencyException : Xeption
    {
        public SpeakerDependencyException(Xeption innerException) :
            base(message: "Speaker dependency error occurred, contact support.", innerException)
        { }
    }
}