using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http.Json;

namespace ENVIORAPIDOAPI.Services
{
    public class ViaCepService
    {
        private readonly HttpClient _http;

        public ViaCepService(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> CepValidoAsync(string cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                return false;

            var response = await _http.GetFromJsonAsync<ViaCepResponse>($"https://brasilapi.com.br/api/cep/v1/{cep}");
            return response is not null && response.erro != true;
        }

        private class ViaCepResponse
        {
            public bool? erro { get; set; }
        }
    }
}