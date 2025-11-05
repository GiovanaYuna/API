using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ENVIORAPIDOAPI.DTOs;
using ENVIORAPIDOAPI.Models;

namespace ENVIORAPIDOAPI.Services
{
    public class EnvioService
    {
        private readonly ViaCepService _viaCep;
        private readonly FreteService _frete;

        private readonly List<Envio> _envios = new();

        public EnvioService(ViaCepService viaCep, FreteService frete)
        {
            _viaCep = viaCep;
            _frete = frete;
        }

        public async Task<(bool sucesso, string mensagem, Envio? envio)> CadastrarEnvioAsync(EnvioRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NomeRemetente) ||
                string.IsNullOrWhiteSpace(dto.CepOrigem) ||
                string.IsNullOrWhiteSpace(dto.CepDestino))
                return (false, "Campos obrigatórios faltando.", null);

            if (!await _viaCep.CepValidoAsync(dto.CepOrigem) ||
                !await _viaCep.CepValidoAsync(dto.CepDestino))
                return (false, "CEP inválido.", null);

            var frete = await _frete.CalcularFreteAsync(dto.CepOrigem, dto.CepDestino);

            decimal valorPAC = 0;
            int prazoPAC = 0;
            decimal valorSedex = 0;
            int prazoSedex = 0;

            decimal.TryParse(frete.valorpac, out valorPAC);
            int.TryParse(frete.prazopac, out prazoPAC);
            decimal.TryParse(frete.valorsedex, out valorSedex);
            int.TryParse(frete.prazosedex, out prazoSedex);

            var envio = new Envio
            {
                NomeRemetente = dto.NomeRemetente,
                Endereco = dto.Endereco,
                CepOrigem = dto.CepOrigem,
                CepDestino = dto.CepDestino,
                LarguraCaixa = dto.LarguraCaixa,
                AlturaCaixa = dto.AlturaCaixa,
                ComprimentoCaixa = dto.ComprimentoCaixa,
                Frete = new FreteResponse
                {
                    ValorPAC = valorPAC,
                    PrazoPAC = prazoPAC,
                    ValorSedex = valorSedex,
                    PrazoSedex = prazoSedex
                }
            };

            _envios.Add(envio);
            return (true, "Cálculo de frete realizado com sucesso.", envio);
        }

        public Envio? ObterPorId(Guid id) =>
            _envios.FirstOrDefault(e => e.Id == id);
    }
}
