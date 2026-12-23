namespace lidiano_santos_DR2_AT.Resolucoes.Exe07;

public class ServicoHospedagem : Servico
{
    private const int CapacidadeCanil = 4;

    public ServicoHospedagem(string nome, string categoria, int anoCriacao, string codigoServico, DateTime dataPrevistaSaida)
        : base(nome, categoria, anoCriacao, codigoServico)
    {
        DataPrevistaSaida = dataPrevistaSaida;
    }

    public DateTime DataPrevistaSaida { get; set; }
    public int VagasOcupadas { get; set; }

    public override bool PodeAgendar()
    {
        bool dentroDoPrazo = DataPrevistaSaida >= DateTime.Today;
        bool temVaga = VagasOcupadas < CapacidadeCanil;
        return dentroDoPrazo && temVaga;
    }

    public override void RegistrarAgendamento()
    {
        VagasOcupadas++;
    }

    public override string DescreverDisponibilidade()
    {
        if (DataPrevistaSaida < DateTime.Today)
        {
            return $"Indisponível (data prevista de saída {DataPrevistaSaida:dd/MM/yyyy} já passou)";
        }
        if (VagasOcupadas >= CapacidadeCanil)
        {
            return "Indisponível (canil lotado)";
        }
        return $"Disponível ({CapacidadeCanil - VagasOcupadas} vaga(s) livre(s) no canil)";
    }

    public override string ObterEstado()
    {
        if (PodeAgendar())
        {
            return "Disponível";
        }
        return "Reservado";
    }
}
