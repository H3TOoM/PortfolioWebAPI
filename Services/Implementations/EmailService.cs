using System.Text.Json;
using PortfolioWebAPI.Configuration;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Services.Implementations
{
    /// <summary>
    /// Email service implementation using SendGrid Web API
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly EmailConfiguration _emailConfig;
        private readonly ILogger<EmailService> _logger;
        private readonly HttpClient _httpClient;

        public EmailService(EmailConfiguration emailConfig, ILogger<EmailService> logger, HttpClient httpClient)
        {
            _emailConfig = emailConfig;
            _logger = logger;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Sends an email asynchronously using SendGrid Web API
        /// </summary>
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                _logger.LogInformation("Attempting to send email to {Recipient} via SendGrid API", to);

                // Prepare the request payload
                var request = new
                {
                    personalizations = new[]
                    {
                        new
                        {
                            to = new[] { new { email = to } }
                        }
                    },
                    from = new { email = _emailConfig.SenderEmail, name = _emailConfig.SenderName },
                    subject = subject,
                    content = new[]
                    {
                        new { type = "text/html", value = body }
                    }
                };

                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                // Add authorization header with API key
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_emailConfig.Password}");

                _logger.LogInformation("Sending email via SendGrid API: From={From}, To={To}, Subject={Subject}", 
                    _emailConfig.SenderEmail, to, subject);

                var response = await _httpClient.PostAsync("https://api.sendgrid.com/v3/mail/send", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Email sent successfully to {Recipient} with subject: {Subject}", to, subject);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("SendGrid API returned error: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    throw new Exception($"SendGrid API error: {response.StatusCode} - {errorContent}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Recipient} with subject: {Subject}. Exception: {Message}", 
                    to, subject, ex.Message);
                throw;
            }
        }
    }
}