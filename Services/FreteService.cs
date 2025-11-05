using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ENVIORAPIDOAPI.Models;
using System.Net.Http.Json;

namespace ENVIORAPIDOAPI.Services
{
    public class FreteService
    {
        private readonly HttpClient _http;

        public FreteService(HttpClient http)
        {
            _http = http;
        }

        public async Task<(string ceporigem, string cepdestino, string valorpac, string prazopac, string valorsedex, string prazosedex)> CalcularFreteAsync(string cepOrigem, string cepDestino)
        {
            var resposta = await _http.GetFromJsonAsync<FreteApiResponse>(
                $"https://api-ficticia-de-frete.exemplo.com/calcular?ceporigem={cepOrigem}&cepdestino={cepDestino}"
            );

            resposta ??= new FreteApiResponse
            {
                ceporigem = cepOrigem,
                cepdestino = cepDestino,
                valorpac = "19.99",
                prazopac = "5",
                valorsedex = "39.90",
                prazosedex = "2"
            };

            return (resposta.ceporigem, resposta.cepdestino, resposta.valorpac, resposta.prazopac, resposta.valorsedex, resposta.prazosedex);
        }

        private class FreteApiResponse
        {
            public string ceporigem { get; set; } = default!;
            public string cepdestino { get; set; } = default!;
            public string valorpac { get; set; } = default!;
            public string prazopac { get; set; } = default!;
            public string valorsedex { get; set; } = default!;
            public string prazosedex { get; set; } = default!;
        }
    }
}