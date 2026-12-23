using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe09;

public class ServicoAgendamento
{
    public void Agendar(Servico servico)
    {
        if (!servico.PodeAgendar())
        {
            throw new AtendimentoJaAgendadoException(servico.CodigoServico);
        }

        // antes do Exe12 aqui tinha um if/is para cada subtipo; agora cada serviço registra o próprio agendamento
        servico.RegistrarAgendamento();

        Console.WriteLine($"Agendamento registrado: {servico.Nome}");
    }
}
