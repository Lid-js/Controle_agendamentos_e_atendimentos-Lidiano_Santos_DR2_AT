using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe09;

public class Exercicio09
{
    public static void Executar()
    {
        ServicoAgendamento agendamento = new ServicoAgendamento();
        ServicoEstetica banho = new ServicoEstetica("Banho e Tosa Completo", "Estética", 2019, "7891000100011", "C1-P02");

        try
        {
            agendamento.Agendar(banho);
            // segundo pedido para a mesma estação, por engano
            agendamento.Agendar(banho);
        }
        catch (AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine($"Não foi possível agendar: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Atendimento do balcão finalizado, sistema continua rodando.");
        }

        string[] codigosDigitados = { "7891000100011", "12345", "78910001000AB", " 7891000100028 " };
        foreach (string digitado in codigosDigitados)
        {
            if (ValidadorCodigo.TryValidarCodigo(digitado, out string codigo))
            {
                Console.WriteLine($"Código válido: {codigo}");
            }
            else
            {
                Console.WriteLine($"Código inválido: \"{digitado}\" (precisa ter 13 números)");
            }
        }
    }
}
