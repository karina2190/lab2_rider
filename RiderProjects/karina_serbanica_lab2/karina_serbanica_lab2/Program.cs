using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using karina_serbanica_lab2.Data;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var connectionString = builder.Configuration.GetConnectionString("karina_serbanica_lab2Context") ?? throw new InvalidOperationException("Connection string 'karina_serbanica_lab2Context' not found.");

builder.Services.AddDbContext<karina_serbanica_lab2Context>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDbContext<LibraryIdentityContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<LibraryIdentityContext>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization(); 

app.MapRazorPages();

app.Run();