using lidiano_santos_DR2_AT.Resolucoes.Exe07;
using lidiano_santos_DR2_AT.Resolucoes.Exe09;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe12;

public class Exercicio12
{
    public static void Executar()
    {
        ServicoAgendamento agendamento = new ServicoAgendamento();
        List<Servico> servicos = new List<Servico>
        {
            new ServicoEstetica("Banho e Tosa Completo", "Estética", 2019, "7891000100011", "C1-P02"),
            new ServicoHospedagem("Hotelzinho Diária", "Hospedagem", 2021, "7891000100028", new DateTime(2030, 12, 31))
        };

        foreach (Servico servico in servicos)
        {
            Console.WriteLine($"{servico.Nome}: {DescritorDeServico.DescreverOndeOuAteQuando(servico)}");
        }

        // o ServicoAgendamento não pergunta mais o tipo: chama RegistrarAgendamento() de cada um
        foreach (Servico servico in servicos)
        {
            agendamento.Agendar(servico);
        }

        try
        {
            agendamento.Agendar(servicos[0]);
        }
        catch (AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine($"Não foi possível agendar: {ex.Message}");
        }

        foreach (Servico servico in servicos)
        {
            Console.WriteLine($"{servico.Nome}: {servico.DescreverDisponibilidade()} | Estado: {servico.ObterEstado()}");
        }
    }
}
