using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ENVIORAPIDOAPI.Data;
using ENVIORAPIDOAPI.Models;
using ENVIORAPIDOAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ENVIORAPIDOAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuthService _authService;

        public UsuariosController(AppDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpPost("cadastrar")]
        public IActionResult Cadastrar(Usuario usuario)
        {
            usuario.SenhaHash = _authService.GerarHash(usuario.SenhaHash);

            usuario.Senha = null;
            
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
            return Ok(usuario);
        }
    }
}