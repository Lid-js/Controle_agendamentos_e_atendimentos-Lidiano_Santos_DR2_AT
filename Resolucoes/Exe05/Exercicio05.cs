namespace lidiano_santos_DR2_AT.Resolucoes.Exe05;

public class Exercicio05
{
    public static (bool Valida, string Nome, string Categoria, string Ano, string Codigo) ParsearLinha(string linha)
    {
        string[] partes = linha.Split(';');
        if (partes.Length < 4)
        {
            return (false, "", "", "", "");
        }
        return (true, partes[0].Trim(), partes[1].Trim(), partes[2].Trim(), partes[3].Trim());
    }

    public static string FormatarResumo(string nome, string categoria, string ano, string codigo)
    {
        return FormatarResumo(nome, categoria, ano, codigo, false);
    }

    public static string FormatarResumo(string nome, string categoria, string ano, string codigo, bool incluirCodigo)
    {
        string resumo = $"{nome} - {categoria} (desde {ano})";
        if (incluirCodigo)
        {
            resumo = resumo + $" | código {codigo}";
        }
        return resumo;
    }

    public static void Executar()
    {
        string[] linhas =
        {
            "Banho e Tosa Completo;Estética;2019;7891000100011",
            "Hotelzinho Diária;Hospedagem;2021;7891000100028",
            "Consulta de Rotina"
        };

        foreach (string linha in linhas)
        {
            var resultado = ParsearLinha(linha);
            if (!resultado.Valida)
            {
                Console.WriteLine($"Linha inválida: {linha}");
                continue;
            }

            Console.WriteLine(FormatarResumo(resultado.Nome, resultado.Categoria, resultado.Ano, resultado.Codigo));
            Console.WriteLine(FormatarResumo(resultado.Nome, resultado.Categoria, resultado.Ano, resultado.Codigo, true));
        }
    }
}
