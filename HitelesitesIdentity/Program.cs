using HitelesitesIdentity;
using HitelesitesIdentity.Models;
using HitelesitesIdentity.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<HitelesitContext>(options => {
    string connStr = builder.Configuration.GetConnectionString("HitelesitConnection"); options.UseMySQL(connStr);
});
builder.Services.AddIdentityServer(options =>
{
    options.IssuerUri = "http://localhost:5000";
})
.AddInMemoryApiScopes(Config.ApiScopes)
.AddInMemoryApiResources(Config.ApiResources)
.AddInMemoryClients(Config.Clients)
.AddResourceOwnerValidator<HitelesitesPasswordValidator>()
.AddProfileService<HitelesitesProfileService>()
.AddDeveloperSigningCredential();

var app = builder.Build();

app.UseIdentityServer();

app.Run();
