using System.Threading.Tasks;

namespace Utilities
{
    public interface IEmailHelper
    {
        Task<bool> IsValidEmail(string email);
        Task SendEmail(string toEmail, string type, string subject, string messageBody);
    }
}
