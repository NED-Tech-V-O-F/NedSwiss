namespace NedSwiss.Core.Interfaces
{
    public interface IMailingService
    {
        Task SendEmailAsync(string mailTo, string subject, string body, IList<IFormFile> attachments = null, string mailfrom = null);
        public string GenerateCode();
    }
}
