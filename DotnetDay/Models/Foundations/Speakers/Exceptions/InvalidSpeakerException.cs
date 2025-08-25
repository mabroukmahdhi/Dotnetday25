using Xeptions;

namespace DotnetDay.Models.Foundations.Speakers.Exceptions
{
    public class InvalidSpeakerException : Xeption
    {
        public InvalidSpeakerException()
            : base(message: "Invalid speaker. Please correct the errors and try again.")
        { }
    }
}