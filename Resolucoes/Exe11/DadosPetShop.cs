using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe11;

// o JsonSerializer não consegue criar um Servico (abstrato), então guardo uma lista por subtipo
public class DadosPetShop
{
    public List<ServicoEstetica> Esteticas { get; set; } = new List<ServicoEstetica>();
    public List<ServicoHospedagem> Hospedagens { get; set; } = new List<ServicoHospedagem>();
}
