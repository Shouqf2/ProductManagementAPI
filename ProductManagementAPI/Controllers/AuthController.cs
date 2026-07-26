using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProductManagementAPI.Controllers

{

    [ApiController]

    [Route("api/[controller]")]

    public class AuthController : ControllerBase

    {

        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IConfiguration configuration;

        public AuthController(

            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)

        {

            this.userManager = userManager;
            this.roleManager = roleManager;
            this.configuration = configuration;

        }

        [HttpPost("register")]

        public async Task<IActionResult> Register(string username, string password)

        {

            if (await roleManager.RoleExistsAsync("User") == false)

            {

                await roleManager.CreateAsync(new IdentityRole("User"));

            }

            if (await roleManager.RoleExistsAsync("Admin") == false)

            {

                await roleManager.CreateAsync(new IdentityRole("Admin"));

            }

            IdentityUser user = new IdentityUser();
            user.UserName = username;
            IdentityResult result =

                await userManager.CreateAsync(user, password);

            if (result.Succeeded == false)

            {

                return BadRequest(result.Errors);

            }

            await userManager.AddToRoleAsync(user, "User");

            return Ok("User registered successfully");

        }

        [HttpPost("login")]

        public async Task<IActionResult> Login(string username, string password)

        {

            IdentityUser? user =

                await userManager.FindByNameAsync(username);

            if (user == null)

            {

                return Unauthorized("Wrong username or password");

            }

            bool correctPassword =

                await userManager.CheckPasswordAsync(user, password);

            if (correctPassword == false)

            {

                return Unauthorized("Wrong username or password");

            }

            IList<string> roles =

                await userManager.GetRolesAsync(user);

            List<Claim> claims = new List<Claim>();

            claims.Add(new Claim(ClaimTypes.Name, user.UserName!));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));

            foreach (string role in roles)

            {

                claims.Add(new Claim(ClaimTypes.Role, role));

            }

            string jwtKey = configuration["Jwt:Key"]!;

            SymmetricSecurityKey key =

                new SymmetricSecurityKey(

                    Encoding.UTF8.GetBytes(jwtKey)

                );

            SigningCredentials credentials =

                new SigningCredentials(

                    key,

                    SecurityAlgorithms.HmacSha256

                );

            JwtSecurityToken token = new JwtSecurityToken(

                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials

            );

            string tokenValue =

                new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new

            {

                token = tokenValue,

                roles = roles

            });

        }

    }

}