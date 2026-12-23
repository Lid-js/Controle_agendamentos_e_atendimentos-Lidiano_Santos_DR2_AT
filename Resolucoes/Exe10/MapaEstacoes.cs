namespace lidiano_santos_DR2_AT.Resolucoes.Exe10;

public class MapaEstacoes
{
    // 3 corredores com 5 posições cada
    private string[,] _estacoes = new string[3, 5];

    public void Guardar(int corredor, int posicao, string codigoServico)
    {
        _estacoes[corredor - 1, posicao - 1] = codigoServico;
    }

    public void Exibir()
    {
        for (int c = 0; c < _estacoes.GetLength(0); c++)
        {
            string linha = $"Corredor {c + 1}: ";
            for (int p = 0; p < _estacoes.GetLength(1); p++)
            {
                string codigo = _estacoes[c, p];
                if (codigo == null)
                {
                    codigo = "-------------";
                }
                linha = linha + $"[{codigo}] ";
            }
            Console.WriteLine(linha);
        }
    }

    public bool Buscar(string codigoServico, out int corredor, out int posicao)
    {
        for (int c = 0; c < _estacoes.GetLength(0); c++)
        {
            for (int p = 0; p < _estacoes.GetLength(1); p++)
            {
                if (_estacoes[c, p] == codigoServico)
                {
                    corredor = c + 1;
                    posicao = p + 1;
                    return true;
                }
            }
        }

        corredor = 0;
        posicao = 0;
        return false;
    }
}
