using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ENVIORAPIDOAPI.Data;
using ENVIORAPIDOAPI.DTOs;
using ENVIORAPIDOAPI.Models;
using ENVIORAPIDOAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ENVIORAPIDOAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnviosController : ControllerBase
    {
        private readonly EnvioService _envioService;

        public EnviosController(EnvioService envioService)
        {
            _envioService = envioService;
        }

        [HttpPost]
        public async Task<IActionResult> CriarEnvio([FromBody] EnvioRequest dto)
        {
            var (sucesso, mensagem, envio) = await _envioService.CadastrarEnvioAsync(dto);

            if (!sucesso)
                return BadRequest(new { mensagem });

            return CreatedAtAction(nameof(ObterEnvio), new { id = envio!.Id }, new
            {
                nomeRemetente = envio.NomeRemetente,
                cepOrigem = envio.CepOrigem,
                cepDestino = envio.CepDestino,
                frete = envio.Frete,
                mensagem = "Envio criado com sucesso."
            });
        }

        [HttpGet("{id}")]
        public IActionResult ObterEnvio(Guid id)
        {
            var envio = _envioService.ObterPorId(id);
            if (envio == null)
                return NotFound(new { mensagem = "Envio não encontrado." });

            return Ok(envio);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarEnvio(Guid id, [FromBody] EnvioRequest dto)
        {
            var envio = _envioService.ObterPorId(id);
            if (envio == null)
                return NotFound(new { mensagem = "Envio não encontrado para atualização." });

            envio.NomeRemetente = dto.NomeRemetente;
            envio.Endereco = dto.Endereco;
            envio.CepOrigem = dto.CepOrigem;
            envio.CepDestino = dto.CepDestino;
            envio.LarguraCaixa = dto.LarguraCaixa;
            envio.AlturaCaixa = dto.AlturaCaixa;
            envio.ComprimentoCaixa = dto.ComprimentoCaixa;

            return NoContent();
        }

        [HttpPatch("{id}/mensagem")]
        public IActionResult AtualizarMensagem(Guid id, [FromBody] string mensagem)
        {
            var envio = _envioService.ObterPorId(id);
            if (envio == null)
                return NotFound(new { mensagem = "Envio não encontrado para atualização parcial." });

            if (mensagem.Length < 3)
                return UnprocessableEntity(new { mensagem = "Mensagem muito curta." });

            return Ok(new { mensagem = "Mensagem atualizada com sucesso." });
        }

        [HttpDelete("{id}")]
        public IActionResult DeletarEnvio(Guid id)
        {
            var envio = _envioService.ObterPorId(id);
            if (envio == null)
                return NotFound(new { mensagem = "Envio não encontrado para exclusão." });

            return StatusCode(403, new { mensagem = "Você não tem permissão para deletar este envio." });
        }

        [HttpHead("{id}")]
        public IActionResult VerificarEnvio(Guid id)
        {
            var envio = _envioService.ObterPorId(id);
            if (envio == null)
                return NotFound();

            return Ok();
        }
        [HttpOptions]
        public IActionResult Opcoes()
        {
            Response.Headers.TryAdd("Allow", "GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS");           
            return Ok();
        }
    }
}
