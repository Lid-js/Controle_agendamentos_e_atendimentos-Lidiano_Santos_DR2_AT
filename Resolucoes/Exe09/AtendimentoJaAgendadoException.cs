namespace lidiano_santos_DR2_AT.Resolucoes.Exe09;

public class AtendimentoJaAgendadoException : Exception
{
    public AtendimentoJaAgendadoException(string codigoServico)
        : base($"O serviço de código {codigoServico} já está com a estação ou vaga ocupada.")
    {
    }
}
