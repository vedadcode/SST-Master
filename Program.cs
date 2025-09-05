using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using iSoftScienceTech.Data;
using System;
using System.Net; // ADD THIS LINE
using System.Net.Mail;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Listen(IPAddress.Any, 5000); // Listen on all IP addresses on port 5000
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
//builder.Logging.AddFile("logs/Log-{Date}.txt");

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();

//--- For Session-----Start----//
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromSeconds(1800);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
//--- For Session-----End----//

// Register the DatabaseContext class
builder.Services.AddSingleton<DatabaseContext>();
var smtpSettings = builder.Configuration.GetSection("SmtpSettings").Get<SmtpSettings>();
builder.Services.AddSingleton(new EmailService(
    smtpSettings.Server,
    smtpSettings.Port,
    smtpSettings.User,
    smtpSettings.Pass
));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseSession(); //--- For Session---------//

app.MapRazorPages();

app.Run();

public class SmtpSettings
{
    public string Server { get; set; }
    public int Port { get; set; }
    public string User { get; set; }
    public string Pass { get; set; }
}

public class EmailService
{
    private readonly string _smtpServer;
    private readonly int _smtpPort;
    private readonly string _smtpUser;
    private readonly string _smtpPass;
    public EmailService(string smtpServer, int smtpPort, string smtpUser, string smtpPass)
    {
        _smtpServer = smtpServer;
        _smtpPort = smtpPort;
        _smtpUser = smtpUser;
        _smtpPass = smtpPass;
    }
    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var mailMessage = new MailMessage
        {
            From = new MailAddress(_smtpUser),
            Subject = subject,
            Body = body,
            IsBodyHtml = true,
        };
        mailMessage.To.Add(toEmail);
        using (var smtpClient = new SmtpClient(_smtpServer, _smtpPort))
        {
            smtpClient.Credentials = new NetworkCredential(_smtpUser, _smtpPass);
            smtpClient.EnableSsl = true;
            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}