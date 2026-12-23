using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe12;

public static class DescritorDeServico
{
    // substitui a cadeia de if/else com is que eu usava para montar esse texto
    public static string DescreverOndeOuAteQuando(Servico servico)
    {
        return servico switch
        {
            ServicoEstetica estetica => $"Atendimento na estação {estetica.EstacaoAtendimento}",
            ServicoHospedagem hospedagem => $"Hospedagem com saída prevista em {hospedagem.DataPrevistaSaida:dd/MM/yyyy}",
            _ => "Tipo de serviço sem descrição"
        };
    }
}
