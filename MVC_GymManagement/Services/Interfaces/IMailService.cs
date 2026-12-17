using MVC_GymManagement.MailHelper;

namespace MVC_GymManagement.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email , CancellationToken ct =default);
    }
}
