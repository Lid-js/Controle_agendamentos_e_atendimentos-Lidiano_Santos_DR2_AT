namespace lidiano_santos_DR2_AT.Resolucoes.Exe04;

public class Exercicio04
{
    public static void Executar()
    {
        Console.WriteLine("Digite um serviço por linha (Nome;Categoria;Ano;Codigo). Linha vazia encerra.");

        string linha = Console.ReadLine();
        while (!string.IsNullOrEmpty(linha))
        {
            string[] partes = linha.Split(';');

            if (partes.Length < 4)
            {
                Console.WriteLine($"Erro: a linha \"{linha}\" tem só {partes.Length} campo(s). São necessários 4.");
            }
            else
            {
                Console.WriteLine($"Serviço: {partes[0]} | Categoria: {partes[1]} | Ano: {partes[2]} | Código: {partes[3]}");
            }

            linha = Console.ReadLine();
        }
    }
}
