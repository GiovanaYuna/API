using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ENVIORAPIDOAPI.DTOs;
using ENVIORAPIDOAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ENVIORAPIDOAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            var (sucesso, mensagem) = await _authService.RegistrarAsync(req);

            if (!sucesso)
                return BadRequest(new { mensagem });

            return Ok(new { mensagem });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var (sucesso, token, mensagem) = await _authService.LoginAsync(req);

            if (!sucesso)
                return BadRequest(new { mensagem });

            return Ok(new { token, mensagem });
        }
    }
}
