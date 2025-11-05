namespace ENVIORAPIDOAPI.DTOs;

public class EnvioRequest
{
    public string NomeRemetente { get; set; } = default!;
    public string Endereco { get; set; } = default!;
    public string CepOrigem { get; set; } = default!;
    public string CepDestino { get; set; } = default!;
    public decimal LarguraCaixa { get; set; }
    public decimal AlturaCaixa { get; set; }
    public decimal ComprimentoCaixa { get; set; }
}

