using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe11;

public static class ConsultaServicos
{
    // busca linear: olha um por um até achar o código
    public static Servico EncontrarPorCodigo(List<Servico> servicos, string codigoServico)
    {
        foreach (Servico servico in servicos)
        {
            if (servico.CodigoServico == codigoServico)
            {
                return servico;
            }
        }
        return null;
    }

    public static ResultadoDisponibilidade BuscarPorCodigo(List<Servico> servicos, string codigoServico)
    {
        Servico servico = EncontrarPorCodigo(servicos, codigoServico);
        if (servico == null)
        {
            return null;
        }
        return new ResultadoDisponibilidade(servico.CodigoServico, servico.Nome, servico.ObterEstado());
    }

    public static string DescreverMensagem(ResultadoDisponibilidade resultado)
    {
        return resultado switch
        {
            null => "Código não encontrado no catálogo.",
            { Estado: "Disponível" } => $"{resultado.Nome} está disponível, pode agendar.",
            { Estado: "Em Atendimento" } => $"{resultado.Nome} está em atendimento agora, escolha outro horário.",
            { Estado: "Reservado" } => $"{resultado.Nome} está todo reservado, sem vaga no momento.",
            _ => "Estado desconhecido."
        };
    }
}
