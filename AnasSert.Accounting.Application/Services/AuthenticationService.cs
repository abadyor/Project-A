using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AnasSert.Accounting.Application.Services
{
    public interface IAuthenticationService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request, string ipAddress = null, string userAgent = null);
        Task<UserDto> RegisterAsync(RegisterRequestDto request, string ipAddress = null, string userAgent = null);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto request, string ipAddress = null, string userAgent = null);
        Task<bool> ValidateTokenAsync(string token);
    }

    public class AuthenticationService : IAuthenticationService
    {
        private readonly IAsyncRepository<User> _userRepository;
        private readonly IAsyncRepository<UserRole> _userRoleRepository;
        private readonly IAsyncRepository<UserCompany> _userCompanyRepository;
        private readonly IAsyncRepository<UserPermission> _userPermissionRepository;
        private readonly IAsyncRepository<Permission> _permissionRepository;
        private readonly IAsyncRepository<Role> _roleRepository;
        private readonly IAsyncRepository<RolePermission> _rolePermissionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;
        private readonly IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto> _securityEventService;

        public AuthenticationService(
            IAsyncRepository<User> userRepository,
            IAsyncRepository<UserRole> userRoleRepository,
            IAsyncRepository<UserCompany> userCompanyRepository,
            IAsyncRepository<UserPermission> userPermissionRepository,
            IAsyncRepository<Permission> permissionRepository,
            IAsyncRepository<Role> roleRepository,
            IAsyncRepository<RolePermission> rolePermissionRepository,
            IUnitOfWork unitOfWork,
            IConfiguration configuration,
            IAuditService auditService,
            IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto> securityEventService)
        {
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _userCompanyRepository = userCompanyRepository;
            _userPermissionRepository = userPermissionRepository;
            _permissionRepository = permissionRepository;
            _roleRepository = roleRepository;
            _rolePermissionRepository = rolePermissionRepository;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _auditService = auditService;
            _securityEventService = securityEventService;
        }



        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, string ipAddress = null, string userAgent = null)
        {
            var user = (await _userRepository.ListAllAsync())
                .FirstOrDefault(u => u.Username == request.Username && !u.IsDeleted);

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            {
                // Log failed login attempt
                await _securityEventService.CreateAsync(new CreateSecurityEventDto
                {
                    EventType = "LoginFailure",
                    Severity = "Warning",
                    IPAddress = ipAddress ?? "127.0.0.1",
                    UserAgent = userAgent,
                    Description = $"Failed login attempt for username: {request.Username}",
                    RiskScore = 10,
                    IsBlocked = false
                }, "System");

                throw new UnauthorizedAccessException("Invalid username or password");
            }

            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException("User account is inactive");
            }

            if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("User account is locked");
            }

            // Update last login
            user.LastLoginDate = DateTime.UtcNow;
            user.FailedLoginAttempts = 0;
            await _userRepository.UpdateAsync(user);

            // Log successful login
            await _securityEventService.CreateAsync(new CreateSecurityEventDto
            {
                EventType = "LoginSuccess",
                Severity = "Information",
                UserId = user.Id,
                IPAddress = ipAddress ?? "127.0.0.1",
                UserAgent = userAgent,
                Description = $"User {user.Username} logged in successfully",
                RiskScore = 0,
                IsBlocked = false
            }, "System");

            // Generate token
            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            // Get user roles, companies, and permissions
            var roles = await GetUserRolesAsync(user.Id);
            var permissions = await GetUserPermissionsAsync(user.Id);
            var companyIds = await GetUserCompaniesAsync(user.Id);

            // Audit log
            await _auditService.LogAsync(new AuditLog
            {
                UserId = user.Id,
                EntityType = nameof(User),
                EntityId = user.Id,
                Action = AuditAction.Login,
                Description = "User logged in",
                ActionDate = DateTime.UtcNow,
                IpAddress = ipAddress,
                UserAgent = userAgent
            });

            return new LoginResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(8),
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    PhoneNumber = user.PhoneNumber,
                    IsActive = user.IsActive,
                    LastLoginDate = user.LastLoginDate,
                    Roles = roles,
                    Permissions = permissions,
                    CompanyIds = companyIds
                }
            };
        }

        public async Task<UserDto> RegisterAsync(RegisterRequestDto request, string ipAddress = null, string userAgent = null)
        {
            var existingUser = (await _userRepository.ListAllAsync())
                .FirstOrDefault(u => u.Username == request.Username || u.Email == request.Email);

            if (existingUser != null)
            {
                throw new Exception("Username or email already exists");
            }

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = HashPassword(request.Password),
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    PhoneNumber = request.PhoneNumber,
                    IsActive = true,
                    EmailConfirmed = false
                };

                _userRepository.Add(user);
                await _unitOfWork.SaveChangesAsync();

                // Log user registration security event
                await _securityEventService.CreateAsync(new CreateSecurityEventDto
                {
                    EventType = "UserRegistration",
                    Severity = "Information",
                    UserId = user.Id,
                    IPAddress = ipAddress ?? "127.0.0.1",
                    UserAgent = userAgent,
                    Description = $"New user {user.Username} registered successfully",
                    RiskScore = 0,
                    IsBlocked = false
                }, "System");

                // Audit log
                await _auditService.LogAsync(new AuditLog
                {
                    UserId = user.Id,
                    EntityType = nameof(User),
                    EntityId = user.Id,
                    Action = AuditAction.Create,
                    Description = "New user registered",
                    ActionDate = DateTime.UtcNow,
                    IpAddress = ipAddress,
                    UserAgent = userAgent
                });

                return new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    PhoneNumber = user.PhoneNumber,
                    IsActive = user.IsActive
                };
            });
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto request, string ipAddress = null, string userAgent = null)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("User not found");
            }

            if (!VerifyPassword(request.CurrentPassword, user.PasswordHash))
            {
                throw new Exception("Current password is incorrect");
            }

            user.PasswordHash = HashPassword(request.NewPassword);
            await _userRepository.UpdateAsync(user);

            // Log password change security event
            await _securityEventService.CreateAsync(new CreateSecurityEventDto
            {
                EventType = "PasswordChange",
                Severity = "Information",
                UserId = userId,
                IPAddress = ipAddress ?? "127.0.0.1",
                UserAgent = userAgent,
                Description = $"Password changed for user {user.Username}",
                RiskScore = 5,
                IsBlocked = false
            }, "System");

            // Audit log
            await _auditService.LogAsync(new AuditLog
            {
                UserId = userId,
                EntityType = nameof(User),
                EntityId = userId,
                Action = AuditAction.Update,
                Description = "Password changed",
                ActionDate = DateTime.UtcNow,
                IpAddress = ipAddress,
                UserAgent = userAgent
            });

            return true;
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "YourSecretKeyHere");

                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private string GenerateJwtToken(User user)
        {
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "YourSecretKeyHere");
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                Issuer = _configuration["Jwt:Issuer"] ?? "AnasSertAccounting",
                Audience = _configuration["Jwt:Audience"] ?? "AnasSertAccounting",
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
        }

        private async Task<List<RoleDto>> GetUserRolesAsync(int userId)
        {
            var userRoles = await _userRoleRepository.ListAllAsync();
            var roles = userRoles
                .Where(ur => ur.UserId == userId && ur.IsActive)
                .Select(ur => ur.Role)
                .Where(r => r != null)
                .ToList();

            var roleDtos = new List<RoleDto>();
            foreach (var role in roles)
            {
                var rolePermissions = await GetRolePermissionsAsync(role.Id);
                roleDtos.Add(new RoleDto
                {
                    Id = role.Id,
                    RoleName = role.RoleName,
                    Description = role.Description,
                    IsSystemRole = role.IsSystemRole,
                    Permissions = rolePermissions
                });
            }

            return roleDtos;
        }

        private async Task<List<PermissionDto>> GetRolePermissionsAsync(int roleId)
        {
            var rolePermissions = await _rolePermissionRepository.ListAllAsync();
            var permissionIds = rolePermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId)
                .ToList();

            if (!permissionIds.Any())
                return new List<PermissionDto>();

            var permissions = await _permissionRepository.ListAllAsync();
            return permissions
                .Where(p => permissionIds.Contains(p.Id))
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    PermissionName = p.PermissionName,
                    Description = p.Description,
                    Module = p.Module.ToString(),
                    PermissionType = p.PermissionType.ToString(),
                    Resource = p.Resource
                })
                .ToList();
        }

        private async Task<List<int>> GetUserCompaniesAsync(int userId)
        {
            var userCompanies = await _userCompanyRepository.ListAllAsync();
            return userCompanies
                .Where(uc => uc.UserId == userId && uc.IsActive)
                .Select(uc => uc.CompanyId)
                .ToList();
        }

        private async Task<List<PermissionDto>> GetUserPermissionsAsync(int userId)
        {
            var userPermissions = await _userPermissionRepository.ListAllAsync();
            var permissionIds = userPermissions
                .Where(up => up.UserId == userId)
                .Select(up => up.PermissionId)
                .ToList();

            if (!permissionIds.Any())
                return new List<PermissionDto>();

            var permissions = await _permissionRepository.ListAllAsync();
            return permissions
                .Where(p => permissionIds.Contains(p.Id))
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    PermissionName = p.PermissionName,
                    Description = p.Description,
                    Module = p.Module.ToString(),
                    PermissionType = p.PermissionType.ToString(),
                    Resource = p.Resource
                })
                .ToList();
        }
    }
}









