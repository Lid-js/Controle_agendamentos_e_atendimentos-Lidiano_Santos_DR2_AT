namespace lidiano_santos_DR2_AT.Resolucoes.Exe13;

public class ContadorDoDia
{
    public int Total { get; private set; }

    public void Contar(object sender, ItemProcessadoEventArgs e)
    {
        Total++;
        Console.WriteLine($"   [contador] agendamentos hoje: {Total}");
    }
}
