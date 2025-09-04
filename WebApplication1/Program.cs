using Azure.Identity;
using Tarker.Booking.API;
using Tarker.Booking.Aplication;
using Tarker.Booking.Coommon;
using Tarker.Booking.External;
using Tarker.Booking.Persistence;

var builder = WebApplication.CreateBuilder(args);

var keyVaultApi = builder.Configuration["keyVaultUrl"];

if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "local")
{
    string tenantId = Environment.GetEnvironmentVariable("tenantId");
    string clientId = Environment.GetEnvironmentVariable("clientId");
    string secretKey = Environment.GetEnvironmentVariable("secretKey");

    var tokenCredentials = new ClientSecretCredential(tenantId, clientId, secretKey);

    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultApi), tokenCredentials);
}
else
{
    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultApi), new DefaultAzureCredential());
}

builder.Services.AddPersistence(builder.Configuration)
    .AddAplication()
    .AddCommon()
    .AddExternal(builder.Configuration)
    .AddWebApi();

builder.Services.AddControllers();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    options.RoutePrefix = string.Empty;
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

// Configure the HTTP request pipeline
