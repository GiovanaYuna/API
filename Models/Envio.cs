using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENVIORAPIDOAPI.Models
{
    public class Envio
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NomeRemetente { get; set; } = default!;
        public string Endereco { get; set; } = default!;
        public string CepOrigem { get; set; } = default!;
        public string CepDestino { get; set; } = default!;
        public decimal LarguraCaixa { get; set; }
        public decimal AlturaCaixa { get; set; }
        public decimal ComprimentoCaixa { get; set; }
        
        public FreteResponse Frete { get; set; } = default!;
    }
}