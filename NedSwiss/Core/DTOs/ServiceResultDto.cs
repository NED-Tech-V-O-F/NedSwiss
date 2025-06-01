namespace NedSwiss.Core.DTOs
{
    public class ServiceResultDto
    {
        public bool Succeeded { get; private set; }
        public List<string> Errors { get; private set; } = new List<string>();

        public static ServiceResultDto Success() => new ServiceResultDto { Succeeded = true };
        public static ServiceResultDto Failure(string error) => new ServiceResultDto { Succeeded = false, Errors = new List<string> { error } };
        public static ServiceResultDto Failure(IEnumerable<string> errors) => new ServiceResultDto { Succeeded = false, Errors = errors.ToList() };
    }
}
