using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text;
using ENVIORAPIDOAPI.Data;
using ENVIORAPIDOAPI.DTOs;
using ENVIORAPIDOAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BCrypt.Net;

namespace ENVIORAPIDOAPI.Services
{
    public class AuthService
{
    private readonly IConfiguration _config;
    private readonly AppDbContext _context;

    public AuthService(IConfiguration config, AppDbContext context)
    {
        _config = config;
        _context = context;
    }

    public string GerarHash(string senha)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(senha);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    public async Task<(bool sucesso, string mensagem)> RegistrarAsync(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Senha))
            return (false, "Email e senha são obrigatórios.");

        var usuarioExistente = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == req.Email);

        if (usuarioExistente != null)
            return (false, "Este e-mail já está cadastrado.");

        var usuario = new Usuario
        {
            Nome = req.Nome,
            Email = req.Email,
            SenhaHash = GerarHash(req.Senha)
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return (true, "Usuário registrado com sucesso!");
    }

    public async Task<(bool sucesso, string? token, string mensagem)> LoginAsync(LoginRequest req)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == req.Email);

        if (usuario == null)
            return (false, null, "Usuário não encontrado.");

        if (!VerificarSenha(req.Senha, usuario.SenhaHash))
            return (false, null, "Senha incorreta.");

        var token = GerarToken(usuario);
        return (true, token, "Login realizado com sucesso.");
    }

    public string GerarToken(Usuario usuario)
    {
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
        var credenciais = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Email),
            new Claim("nome", usuario.Nome),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credenciais
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public bool VerificarSenha(string senhaDigitada, string senhaHash)
    {
        var hashDigitado = GerarHash(senhaDigitada);
        return hashDigitado == senhaHash;
    }
}

}
