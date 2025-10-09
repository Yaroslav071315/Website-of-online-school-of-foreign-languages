namespace Website_of_online_school_of_foreign_languages.Services
{
    public class EmailService : IEmailService
    {
        public Task SendEmailAsync(string toEmail, string subject, string message)
        {
            System.Console.WriteLine($"[EmailService] Email to: {toEmail}\nSubject: {subject}\nMessage: {message}");
            return Task.CompletedTask;
        }
    }
}
