using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class SpeakerValidationException : Xeption
    {
        public SpeakerValidationException(Xeption innerException)
            : base(message: "Speaker validation errors occurred, please try again.",
                  innerException)
        { }
    }
}