using _04_Using_JWT.Models;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




// jwt

//Add the services to authenticate a user using tokens.. This code is to be written 
//for the application that authenticates/authorizes a request. Not for Issuing a token
builder.Services.AddAuthentication(options =>
{
     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
     .AddJwtBearer(c =>
     {
         c.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
         {
             ValidateAudience = true,
             ValidateIssuer = true,
             ValidateLifetime = true,
             ValidateIssuerSigningKey = true,
             ValidIssuer =builder.Configuration.GetValue<string>("Jwt:issuer"),
             ValidAudience =builder.Configuration.GetValue<string>("Jwt:audience"),
             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("Jwt:secret")))
         };
     });

     


var connectonstring = builder.Configuration.GetConnectionString("dbcs") ?? throw new InvalidOperationException("connectonstring not found");
builder.Services.AddDbContext<DbsetProductsContext>(options=>options.UseSqlServer(connectonstring));


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
