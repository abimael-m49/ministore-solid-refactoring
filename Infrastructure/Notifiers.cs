using MiniStoreRefactored.Domain;

namespace MiniStoreRefactored.Infrastructure
{
    public class ConsoleEmailNotifier : IEmailNotifier
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"[EMAIL] Para: {to}");
            Console.WriteLine($"[EMAIL] Asunto: {subject}");
            Console.WriteLine($"[EMAIL] Mensaje: {body}");
        }
    }
}
