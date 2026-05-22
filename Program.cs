using src.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using src.Middleware;
using System;
using src.Services.Interfaces.Newsletter;
using src.Services.Newsletter;
using src.Data.Repositories.Interfaces.Newsletter.Smtp;
using src.Data.Repositories.Newsletter.Smtp;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using src.Data.Repositories.Interfaces.Newsletter.Mailing;
using src.Data.Repositories.Newsletter.Mailing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var appKey = builder.Configuration["AppKey"]
    ?? throw new InvalidOperationException("AppKey não definida.");

builder.Services.AddSingleton<IEncryptionService>(_ => new AesGcmEncryptionService(appKey));

builder.Services.AddScoped<ISmtpConfigRepository, SmtpConfigRepository>();
builder.Services.AddScoped<ISmtpConfigService, SmtpConfigService>();

builder.Services.AddScoped<IMailerService, MailerService>();

builder.Services.AddScoped<IEmailRecipientRepository, EmailRecipientRepository>();
builder.Services.AddScoped<IEmailRecipientService, EmailRecipientService>();

builder.Services.AddScoped<IMailingListRepository, MailingListRepository>();
builder.Services.AddScoped<IMailingListService, MailingListService>();


var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "Aska-job API";
    options.Theme = ScalarTheme.DeepSpace;
});

app.MapGet("/", () => Results.Redirect("/scalar/v1"));

app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();