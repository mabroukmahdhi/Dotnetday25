using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class NullSpeakerException : Xeption
    {
        public NullSpeakerException()
            : base(message: "Speaker is null.")
        { }
    }
}