using System.Net.Http.Headers;
using System.Net.Http.Json;
using LearnIn.Application.Interfaces.SMTP;
using Microsoft.Extensions.Configuration;

namespace LearnIn.Infrastructure.SMTP;

public sealed class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private static readonly HttpClient _http = new();

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string subject, string body, string email)
    {
        var apiKey = _config["EmailSettings:ResendApiKey"];

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.resend.com/emails");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = JsonContent.Create(new
        {
            from = "LearnIn <onboarding@resend.dev>",
            to = new[] { email },
            subject,
            html = body
        });

        var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Resend failed ({(int)response.StatusCode}): {error}");
        }
    }
}