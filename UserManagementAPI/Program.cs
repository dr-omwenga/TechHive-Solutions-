using Microsoft.EntityFrameworkCore;
using Serilog;
using UserManagementAPI.Data;
using UserManagementAPI.Middleware;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddScoped<IUserRequestValidator, UserRequestValidator>();
builder.Services.AddDbContext<UserDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("UserManagementDb")));

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseMiddleware<LoggingMiddleware>();
app.UseJwtAuthentication();

app.MapControllers();

Log.Information("Application startup complete.");

using (var scope = app.Services.CreateScope()) {
	var dbContext = scope.ServiceProvider.GetRequiredService<UserDbContext>();
	await dbContext.Database.EnsureCreatedAsync();

	if (!await dbContext.Users.AnyAsync()){
		dbContext.Users.AddRange(
			new User { Name = "Ava Patel", Email = "ava.patel@techhive.local", Department = "HR", JobTitle = "HR Specialist" },
			new User { Name = "Noah Brooks", Email = "noah.brooks@techhive.local", Department = "IT", JobTitle = "Systems Administrator" });
		await dbContext.SaveChangesAsync();
	}
}

app.Run();

public partial class Program;
