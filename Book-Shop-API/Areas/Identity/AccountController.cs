using Book_Shop_API.Data;
using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;
using Book_Shop_API.Models;
using Book_Shop_API.Repositories.IRepositories;
using Book_Shop_API.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace Book_Shop_API.Areas.Identity
{
    [Route("api/auth")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<ApplicationUserOTP> _applicationUserOTPRepository;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            IRepository<ApplicationUserOTP> applicationUserOTPRepository,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _applicationUserOTPRepository = applicationUserOTPRepository;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _configuration = configuration;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            var userExists = await _userManager.FindByEmailAsync(registerRequest.Email);
            if (userExists != null)
            {
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "User already exists" });
            }

            ApplicationUser user = new()
            {
                Email = registerRequest.Email,
                UserName = registerRequest.UserName,
                FullName = registerRequest.FullName,
            };

            var result = await _userManager.CreateAsync(user, registerRequest.Password);

            if (!result.Succeeded)
            {
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Registration failed", Errors = result.Errors.Select(e => e.Description) });
            }

            await _userManager.AddToRoleAsync(user, SD.CUSTOMER_ROLE);

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action("Confirm", "Account", new { token = token, userId = user.Id }, Request.Scheme);

            await _emailSender.SendEmailAsync(registerRequest.Email,
                "BookShop - Confirm Your Email",
                $"<h1>Please Confirm Your Email By Clicking <a href='{link}'>Here</a>.</h1>"
                );

            return Ok(new AuthResponse { IsSuccess = true, Message = "User created successfully. Please confirm your email." });
        }

        [HttpGet("Confirm")]
        public async Task<IActionResult> Confirm(string token, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return NotFound(new AuthResponse { IsSuccess = false, Message = "User not found" });

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Email confirmation failed", Errors = result.Errors.Select(e => e.Description) });

            return Ok(new AuthResponse { IsSuccess = true, Message = "Email confirmed successfully" });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.EmailOrUserName) ?? await _userManager.FindByNameAsync(loginRequest.EmailOrUserName);

            if (user is null)
                return Unauthorized(new AuthResponse { IsSuccess = false, Message = "Invalid UserName or Password" });

            var result = await _signInManager.PasswordSignInAsync(user, loginRequest.Password, false, true);

            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                    return Unauthorized(new AuthResponse { IsSuccess = false, Message = $"User locked out until {user.LockoutEnd}" });

                return Unauthorized(new AuthResponse { IsSuccess = false, Message = "Invalid UserName or Password" });
            }

            var token = await GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return Ok(new AuthResponse
            {
                IsSuccess = true,
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(2), // Assuming 2 hours expiration for access token
                Message = "Login successful"
            });
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] TokenRequest tokenRequest)
        {
            if (tokenRequest is null)
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Invalid client request" });

            var principal = GetPrincipalFromExpiredToken(tokenRequest.AccessToken);
            if (principal == null)
            {
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Invalid access token or refresh token" });
            }

            // We can retrieve user by Name/Email claim, or by Id if we added it
            // Default Identity adds ClaimTypes.NameIdentifier as UserId
            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Invalid access token" });

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || user.RefreshToken != tokenRequest.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Invalid access token or refresh token" });
            }

            var newAccessToken = await GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            await _userManager.UpdateAsync(user);

            return Ok(new AuthResponse
            {
                IsSuccess = true,
                Token = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                Message = "Token refreshed successfully"
            });
        }

        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.EmailOrUserName) ?? await _userManager.FindByNameAsync(request.EmailOrUserName);

            if (user is null)
                return NotFound(new AuthResponse { IsSuccess = false, Message = "User not found" });

            if (!user.EmailConfirmed)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var link = Url.Action(nameof(Confirm), "Account", new { token = token, userId = user.Id }, Request.Scheme);

                await _emailSender.SendEmailAsync(user.Email!,
                    "Resend: BookShop - Confirm Your Email",
                    $"<h1>Please Confirm Your Email By Clicking <a href='{link}'>Here</a>.</h1>"
                    );
            }

            return Ok(new AuthResponse { IsSuccess = true, Message = "Confirmation email sent if user exists and is not confirmed" });
        }

        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.EmailOrUserName) ?? await _userManager.FindByNameAsync(request.EmailOrUserName);

            if (user is null)
                return NotFound(new AuthResponse { IsSuccess = false, Message = "User not found" });

            var otp = new Random().Next(1000, 9999).ToString();

            // Cleanup old OTPs? Maybe later. For now just check limiting.
            var recentOtps = await _applicationUserOTPRepository.GetAllAsync(e => e.ApplicationUserId == user.Id && e.CreateAt > DateTime.UtcNow.AddMinutes(-15));
            if (recentOtps.Count() > 5)
            {
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Too many attempts. Please try again later." });
            }

            await _applicationUserOTPRepository.CreateAsync(new ApplicationUserOTP
            {
                OTP = otp,
                ApplicationUserId = user.Id,
                ValidTo = DateTime.UtcNow.AddMinutes(5), // 5 min expiry
                isValid = true
            });
            await _applicationUserOTPRepository.CommitAsync();

            await _emailSender.SendEmailAsync(user.Email!, "BookShop - Reset Password OTP", $"<h1>Your OTP is: {otp}</h1>");

            return Ok(new AuthResponse { IsSuccess = true, Message = "OTP sent to email", Token = user.Id }); // Return UserId as 'Token' purely for frontend convenience if needed, or structured data
        }

        [HttpPost("ValidateOTP")]
        public async Task<IActionResult> ValidateOTP(ValidateOTPRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user is null) return NotFound(new AuthResponse { IsSuccess = false, Message = "User not found" });

            var validOTPs = await _applicationUserOTPRepository.GetAllAsync(e => e.ApplicationUserId == request.UserId && e.isValid && e.ValidTo > DateTime.UtcNow);
            var otpRecord = validOTPs.FirstOrDefault(e => e.OTP == request.OTP);

            if (otpRecord == null)
            {
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Invalid or expired OTP" });
            }

            // Invalidate OTP after use
            otpRecord.isValid = false;
            // We need to update the repository to support Update or just save changes if tracked.
            // Assuming EF Core tracking is on by default for GetAsync unless specified otherwise.
            // Wait, Repository.GetAsync has 'tracked=false' default. GetAllAsync returns list, might not be tracked if not configured.
            // Let's assume we can just save since we fetched it. But Repository.GetAllAsync implementation:
            // return await query.ToListAsync(); -> If dbSet was used directly, it is tracked by default unless AsNoTracking is used.
            // Repository.GetAllAsync implementation: IQueryable<T> query = dbSet; ... return await query.ToListAsync();
            // It IS tracked. So SaveAsync/CommitAsync should work.
            await _applicationUserOTPRepository.CommitAsync();

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            return Ok(new AuthResponse { IsSuccess = true, Message = "OTP Validated", Token = resetToken });
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user is null) return NotFound(new AuthResponse { IsSuccess = false, Message = "User not found" });

            if (string.IsNullOrEmpty(request.Token))
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Token is required" });

            var result = await _userManager.ResetPasswordAsync(user, request.Token, request.Password);

            if (!result.Succeeded)
            {
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Password reset failed", Errors = result.Errors.Select(e => e.Description) });
            }

            return Ok(new AuthResponse { IsSuccess = true, Message = "Password changed successfully" });
        }

        [Authorize]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new AuthResponse { IsSuccess = false, Message = "User not authenticated" });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound(new AuthResponse { IsSuccess = false, Message = "User not found" });

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(new AuthResponse { IsSuccess = false, Message = "Password change failed", Errors = result.Errors.Select(e => e.Description) });
            }

            return Ok(new AuthResponse { IsSuccess = true, Message = "Password changed successfully" });
        }

        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new AuthResponse { IsSuccess = false, Message = "User not authenticated" });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = DateTime.MinValue;
            await _userManager.UpdateAsync(user);

            return Ok(new AuthResponse { IsSuccess = true, Message = "Logged out successfully" });
        }

        private async Task<string> GenerateJwtToken(ApplicationUser user)
        {
            var jwtSettings = _configuration.GetSection("ApiSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"] ?? "ThisIsASecretKeyForJwtTokenGeneration1234567890");

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2), // Access token expiry
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string? token)
        {
            var jwtSettings = _configuration.GetSection("ApiSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"] ?? "ThisIsASecretKeyForJwtTokenGeneration1234567890");

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateLifetime = false // Ignore expiration
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
                if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                    throw new SecurityTokenException("Invalid token");

                return principal;
            }
            catch
            {
                return null;
            }
        }
    }
}
