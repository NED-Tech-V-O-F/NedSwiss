using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Helpers;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.EF.Data;

namespace NedSwiss.EF.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly JWT _jwt;
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context,
            IMapper mapper,
            IOptions<JWT> jwt,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _mapper = mapper;
            _jwt = jwt.Value;
            _unitOfWork = unitOfWork;
        }
        // ... (constructor and other methods) ...

        public async Task<bool> DeleteEmployeeAsync(int employeeId) // deletedByUserName for auditing (optional)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(employeeId);
            if (employee == null)
            {
                return false; // Task not found
            }
            var user = await _userManager.FindByIdAsync(employee.ApplicationUserId);
            var tasks=await _unitOfWork.Tasks.GetQueryable(t=>t.AssignedEmployeeId==employee.Id).ToListAsync();
            foreach (var task in tasks)
            {
               await _unitOfWork.Tasks.DeleteAsync(task);
            }

            await _unitOfWork.Employees.DeleteAsync(employee); // Mark as updated for soft delete
            await _unitOfWork.CompleteAsync();

            // Optionally, delete the user account
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    // Handle errors if needed
                    return false;
                }
            }

            return true;


        }
        public async Task<AuthDTO> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
                return new AuthDTO { Message = "Your Password Or Email Is Not Correct !!" };

            // check if the employee is suspended 
            var employee = await _unitOfWork.Employees.GetByAppUserIdAsync(user.Id);
            if (employee == null)
                return new AuthDTO { Message = "Employee not found." };
            if (!employee.IsActive)
                return new AuthDTO { Message = "Your account is suspended. Please contact support." };

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
            if (!result.Succeeded)
                return new AuthDTO { Message = "Your Password Or Email Is Not Correct !!" };

            // Optionally check for email confirmation, lockout, etc.

            var roles = await _userManager.GetRolesAsync(user);
            var jwtToken = await CreateJwtToken(user, roles);

            return new AuthDTO
            {
                Email = user.Email,
                IsAuthenticated = true,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                ExpiresOn = jwtToken.ValidTo,
                Name = user.Name,
                Id = employee.Id,
                Roles = roles.ToList()
            };
        }

        public async Task<AuthDTO> RegisterEmployeeAsync(string name, string position, string department, string email, string password, string phone,string Address,string motes)
        {
            if (await _userManager.FindByEmailAsync(email) != null)
                return new AuthDTO { Message = "Email is already registered!" };

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Name = name,
                PhoneNumber = phone,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthDTO { Message = errors };
            }

            var employee = new Employee
            {
                Name = name,
                Position = position,
                Department = department,
                ApplicationUserId = user.Id,
                CreatedAt= DateTime.UtcNow,
                Notes = motes,
                Address = Address,
                

            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var roles = await _userManager.GetRolesAsync(user);
            var jwtToken = await CreateJwtToken(user, roles);

            return new AuthDTO
            {
                Email = user.Email,
                IsAuthenticated = true,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                ExpiresOn = jwtToken.ValidTo,
                Name=user.Name,
                Roles = roles.ToList()
            };
        }

        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user, IList<string> roles)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roleClaims = roles.Select(r => new Claim(ClaimTypes.Role, r));

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? "")
            }
            .Union(userClaims)
            .Union(roleClaims);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                signingCredentials: creds
            );

            return token;
        }
    }
}
