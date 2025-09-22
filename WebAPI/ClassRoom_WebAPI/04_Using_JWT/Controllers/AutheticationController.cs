using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using _04_Using_JWT.Model;
using _04_Using_JWT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace _04_Using_JWT.Controllers
{
    [ApiController]
    [Route("api/Auth")]
    public class AutheticationController : ControllerBase
    {

        private DbsetProductsContext db;
        private IConfiguration config;


        public AutheticationController(DbsetProductsContext db, IConfiguration _config)
        {
            this.db = db;
            config = _config;
        }

        [HttpPost]
        [Route("Login")]
        public ActionResult<dynamic> Login(LoginInModel model)
        {
            Console.WriteLine($"{model.Username}");

            TryValidateModel(model);
            if (ModelState.IsValid)
            {
                var user = db.Users.SingleOrDefault(s => s.Username == model.Username && s.Password == model.Password);

                if (user != null)
                {
                    var token = GenerateToken(user);
                    return Ok(new { user.FUllname, user.Email, user.Username, user.Role, Token = token });
                }
                else
                {
                    return Unauthorized();// status code 403
                }
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        // [Authorize]
        [HttpGet]
        [Route("Products")]
        public ActionResult<IEnumerable<Product>> GetProducts()
        {
            var products = db.Products1.ToList();
            return Ok(products);
        }


        [NonAction]
        private string GenerateToken(User user)
        {
            //This is a claims list that defined who are the subject, what is to be checked and 
            //who are the audience for the claim

            var claims = new List<Claim>
     {
         new Claim(JwtRegisteredClaimNames.Sub, user.FUllname),
         new Claim(JwtRegisteredClaimNames.Email, user.Email),
         new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
     };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.GetValue<string>("Jwt:secret")));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: config.GetValue<string>("Jwt:issuer"),
                audience: config.GetValue<string>("Jwt:audience"),
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials
            );
            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenString;
        }
    }
}