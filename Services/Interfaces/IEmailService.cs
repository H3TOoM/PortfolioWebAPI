namespace PortfolioWebAPI.Services.Interfaces
{
    /// <summary>
    /// Email service interface for sending emails
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends an email to the specified recipient
        /// </summary>
        /// <param name="to">Recipient email address</param>
        /// <param name="subject">Email subject</param>
        /// <param name="body">Email body (HTML or plain text)</param>
        /// <returns>Task representing the asynchronous operation</returns>
        Task SendEmailAsync(string to, string subject, string body);
    }
}