namespace lidiano_santos_DR2_AT.Resolucoes.Exe13;

public class Exercicio13
{
    public static void Executar()
    {
        string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");
        if (!Directory.Exists(pasta))
        {
            Directory.CreateDirectory(pasta);
        }

        MenuPetShop menu = new MenuPetShop(Path.Combine(pasta, "petshop.json"));
        LogEmArquivo log = new LogEmArquivo(Path.Combine(pasta, "log_agendamentos.txt"));
        ContadorDoDia contador = new ContadorDoDia();

        menu.ItemProcessado += log.Registrar;
        menu.ItemProcessado += contador.Contar;

        menu.Executar();

        Console.WriteLine($"Agendamentos registrados hoje: {contador.Total}");
    }
}
