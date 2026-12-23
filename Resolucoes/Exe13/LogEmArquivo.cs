namespace lidiano_santos_DR2_AT.Resolucoes.Exe13;

public class LogEmArquivo
{
    private readonly string _caminho;

    public LogEmArquivo(string caminho)
    {
        _caminho = caminho;
    }

    public void Registrar(object sender, ItemProcessadoEventArgs e)
    {
        string linha = $"{e.Momento:dd/MM/yyyy HH:mm:ss} - agendamento de {e.Item.Nome} ({e.Item.CodigoServico})";
        File.AppendAllText(_caminho, linha + Environment.NewLine);
        Console.WriteLine("   [log] agendamento gravado no arquivo de log");
    }
}
