using Elite_Services_Hub.Actions;
using Elite_Services_Hub.Changes;
using Elite_Services_Hub.Model;
using Elite_Services_Hub.ViewModel;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Security.Claims;
using System.Text;

namespace Elite_Services_Hub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationUserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        private readonly SignInManager<ApplicationUser> signInManager;

        public ApplicationUserController(
            IWebHostEnvironment env,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _context = context;
            _env = env;
            this.signInManager = signInManager;
        }

        /*----------------------------------------------------------------------------------------------*/


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if user already exists by email or phone number
            var existingUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email || u.Phone == model.PhoneNumber);

            if (existingUser != null)
                return Conflict(new { message = "User already exists with this email or phone number." });

            var user = new ApplicationUser
            {
                UserName = model.Email, // You can also use model.Name if preferred
                Email = model.Email,
                Phone = model.PhoneNumber,
                Name = model.Username,
                ApplicationUserTypeId = (int)model.UserType,
                ApplicationUserStatusId = (int)ApplicationUserStatusEnum.Active,
                LastActive = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                JoinedDate = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return StatusCode(500, result.Errors);

            return Ok(new
            {
                message = "User registered successfully",
                userId = user.Id
            });
        }


        /*----------------------------------------------------------------------------------------------*/


        [HttpPost("register-with-role")]
        public async Task<IActionResult> RegisterWithRole([FromBody] RegisterWithRoleViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate role type (Only Customer or ServiceProvider)
            if (model.ApplicationUserTypeId != (int)ApplicationUserTypeEnum.Customer &&
                model.ApplicationUserTypeId != (int)ApplicationUserTypeEnum.ServiceProvider)
            {
                return BadRequest(new { message = "Invalid role selected. Please choose Customer or Service Provider." });
            }

            // Check if user already exists by email or phone number
            var existingUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email || u.Phone == model.PhoneNumber);

            if (existingUser != null)
                return Conflict(new { message = "User already exists with this email or phone number." });

            var user = new ApplicationUser
            {
                UserName = model.Name, // 👈 email used as login username
                Email = model.Email,
                Phone = model.PhoneNumber,
               // Password = model.Password,
                Name = model.Name,
                ApplicationUserTypeId = model.ApplicationUserTypeId,
                ApplicationUserStatusId = (int)ApplicationUserStatusEnum.Active,
                LastActive = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                JoinedDate = DateTime.Now
            };

            // ✅ Use password provided in request
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return StatusCode(500, result.Errors);

            // Assign Role based on enum
            string roleName = ((ApplicationUserTypeEnum)model.ApplicationUserTypeId).ToString();
            await _userManager.AddToRoleAsync(user, roleName);

            return Ok(new
            {
                message = $"{roleName} registered successfully",
                userId = user.Id,
                role = roleName
            });
        }


        /*----------------------------------------------------------------------------------------------*/


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Step 1: Get user by email
            ApplicationUser user = await _userManager.FindByEmailAsync(model.Email.ToLower());
            if (user == null)
                return Unauthorized(new { message = "Invalid credentials (user not found)" });

            // ✅ Step 2: Check password using UserManager (DON'T compare manually)
            var isCorrect = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isCorrect)
                return Unauthorized(new { message = "Invalid credentials (password mismatch)" });

            // ✅ Step 3: Generate JWT token if credentials are valid
            var userRoles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var secret = _configuration["JWT:Secret"];
            if (string.IsNullOrEmpty(secret))
                return StatusCode(500, new { message = "JWT Secret not found in configuration" });

            var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddDays(7),
                claims: claims,
                signingCredentials: new SigningCredentials(authKey, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo,
                userId = user.Id,
                role = userRoles.FirstOrDefault()
            });
        }
 /*----------------------------------------------------------------------------------------------*/

        [HttpGet("users-with-roles")]
                public async Task<IActionResult> GetAllUsersWithRoles()
                {
                    var users = await _userManager.Users.ToListAsync();

                    var userList = new List<object>();

                    foreach (var user in users)
                    {
                        var roles = await _userManager.GetRolesAsync(user);

                        userList.Add(new
                        {
                            user.Id,
                            user.Name,
                            user.Email,
                            user.Phone,
                            Role = roles.FirstOrDefault(), // or `roles` if you want list
                            user.ApplicationUserTypeId,
                            user.ApplicationUserStatusId,
                            user.JoinedDate
                        });
                    }

                    return Ok(userList);
                }

        /*----------------------------------------------------------------------------------------------*/


      

        /*----------------------------------------------------------------------------------------------*/


     

    }
}
