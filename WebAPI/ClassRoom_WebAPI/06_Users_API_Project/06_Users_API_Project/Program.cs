using _06_dbset_users_API_Project.Repository;
using _06_Users_API_Project.Interface;
using _06_Users_API_Project.Model;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionstring = builder.Configuration.GetConnectionString("dbcs") ?? throw new InvalidOperationException("Connection string not found ");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionstring));
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddCors(options => options.AddPolicy("BlazorYtPolicy", policybuilder =>
{
    policybuilder.WithOrigins("http://localhost:5237");
    policybuilder.AllowAnyHeader();
    policybuilder.AllowAnyMethod();
}));



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.UseCors("BlazorYtPolicy");

app.MapControllers();

app.Run();
 