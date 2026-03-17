using AiAssistant.Api.Utils;
using AiAssistant.Api.Infrastructure.Llm;
using AiAssistant.Api.Infrastructure.Search;
using AiAssistant.Api.Services;
// to linjer lagt til for autentisering
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// To linjer lagt til for autentisaring
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
builder.Services.AddAuthorization();

var corsPolicyName = "Frontend";

builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicyName, policy =>
    {
        policy.WithOrigins(
        "http://localhost:5173",
        "http://localhost:5174", 
        "https://witty-coast-08a7c1a03.4.azurestaticapps.net"
        )
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// App services
builder.Services.AddSingleton<SystemTextJson>();
builder.Services.AddHttpClient();

builder.Services.AddSingleton<IChatCompletionClient, AzureOpenAiRestClient>();
builder.Services.AddSingleton<IAzureSearchClient, AzureSearchRestClient>();

builder.Services.AddSingleton<PromptBuilder>();
builder.Services.AddSingleton<RetrievalService>();
builder.Services.AddSingleton<ChatService>();

var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AI Assistant API V1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

app.UseCors(corsPolicyName);

// To linjer lagt til for autentisering
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
