namespace lidiano_santos_DR2_AT.Resolucoes.Exe07;

public class ServicoEstetica : Servico
{
    public ServicoEstetica(string nome, string categoria, int anoCriacao, string codigoServico, string estacaoAtendimento)
        : base(nome, categoria, anoCriacao, codigoServico)
    {
        EstacaoAtendimento = estacaoAtendimento;
    }

    // corredor e posição na loja, ex.: "C1-P02". Só é definida no construtor (Exe12).
    public string EstacaoAtendimento { get; }

    // true quando já tem um pet na estação neste horário
    public bool Ocupada { get; set; }

    public override bool PodeAgendar()
    {
        return !Ocupada;
    }

    public override void RegistrarAgendamento()
    {
        Ocupada = true;
    }

    public override string DescreverDisponibilidade()
    {
        if (Ocupada)
        {
            return $"Indisponível (estação {EstacaoAtendimento} ocupada por outro pet neste horário)";
        }
        return $"Disponível na estação {EstacaoAtendimento}";
    }

    public override string ObterEstado()
    {
        if (Ocupada)
        {
            return "Em Atendimento";
        }
        return "Disponível";
    }
}
