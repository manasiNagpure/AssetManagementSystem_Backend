using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models.DTOs;
using log4net;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AssetManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("DefaultCORS")]
    public class AuthController : ControllerBase
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(AuthController));
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;

        public AuthController(IAuthService authService, ITokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDTO request)
        {
            log.Info($"Register endpoint called for username: {request.Username}");
            try
            {
                var employee = await _authService.Register(request);
                var token = await _tokenService.GenerateToken(employee);

                log.Info($"User registered: {request.Username}");
                return Ok(new { user = employee, token });
            }
            catch (Exception ex)
            {
                log.Error("Error in Register", ex);
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            log.Info($"Login endpoint called for username: {request.Username}");
            try
            {
                var token = await _authService.Login(request);
                log.Info($"Login successful for: {request.Username}");
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                log.Warn($"Login failed for {request.Username}", ex);
                return Unauthorized(new { error = ex.Message });
            }
        }
    }
}
