using VladenAuth.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Bind and register EmailSettings from configuration
var emailSettings = builder.Configuration
    .GetSection(EmailSettings.SectionName)
    .Get<EmailSettings>()
    ?? throw new InvalidOperationException("Email configuration section is missing.");

builder.Services.AddSingleton(emailSettings);
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
