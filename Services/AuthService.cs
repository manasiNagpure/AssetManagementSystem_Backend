using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AssetManagementSystem.Models.DTOs;
using AutoMapper;
using log4net;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class AuthService : IAuthService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(AuthService));

        private readonly IRepository<int, Employee> _employeeRepo;
        private readonly IRepository<string, User> _userRepo;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;

        public AuthService(IRepository<int, Employee> employeeRepo, IRepository<string, User> userRepo, IMapper mapper, ITokenService tokenService)
        {
            _employeeRepo = employeeRepo;
            _userRepo = userRepo;
            _mapper = mapper;
            _tokenService = tokenService;
        }

        public async Task<EmployeeDTO> Register(RegisterRequestDTO request)
        {
            log.Info($"Register called for username={request.Username}");
            try
            {
                var existingUser = await _userRepo.GetById(request.Username);
                if (existingUser != null)
                {
                    log.Warn("Username already exists");
                    throw new Exception("Username already exists.");
                }

                var role = string.IsNullOrEmpty(request.Role) ? "Employee" : request.Role;

                var employee = new Employee
                {
                    Name = request.Name,
                    Gender = request.Gender,
                    ContactNumber = request.ContactNumber,
                    Address = request.Address,
                    Role = role
                };

                var createdEmployee = await _employeeRepo.Add(employee);

                using var hmac = new HMACSHA512();
                var passwordSalt = hmac.Key;
                var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(request.Password));

                var user = new User
                {
                    Username = request.Username,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    Role = role,
                    EmployeeId = createdEmployee.EmployeeId
                };

                await _userRepo.Add(user);

                log.Info("Registration successful");
                return _mapper.Map<EmployeeDTO>(createdEmployee);
            }
            catch (Exception ex)
            {
                log.Error("Error in Register", ex);
                throw;
            }
        }

        public async Task<string> Login(LoginRequestDTO request)
        {
            log.Info($"Login attempt for username={request.Username}");
            try
            {
                var user = await _userRepo.GetById(request.Username);
                if (user == null)
                {
                    log.Warn("Username not found");
                    throw new Exception("Invalid username or password.");
                }

                using var hmac = new HMACSHA512(user.PasswordSalt);
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(request.Password));

                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != user.PasswordHash[i])
                    {
                        log.Warn("Invalid password");
                        throw new Exception("Invalid username or password.");
                    }
                }

                var employee = await _employeeRepo.GetById(user.EmployeeId);
                var employeeDto = _mapper.Map<EmployeeDTO>(employee);
                employeeDto.Username = user.Username;
                employeeDto.Role = user.Role;

                var token = await _tokenService.GenerateToken(employeeDto);
                log.Info("Login successful");
                return token;
            }
            catch (Exception ex)
            {
                log.Error("Error in Login", ex);
                throw;
            }
        }
    }
}
