namespace lidiano_santos_DR2_AT.Resolucoes.Exe10;

public class Exercicio10
{
    private static void MostrarBusca(MapaEstacoes mapa, string codigo)
    {
        if (mapa.Buscar(codigo, out int corredor, out int posicao))
        {
            Console.WriteLine($"Código {codigo}: corredor {corredor}, posição {posicao}");
        }
        else
        {
            Console.WriteLine($"Código {codigo}: não está em nenhuma estação");
        }
    }

    public static void Executar()
    {
        MapaEstacoes mapa = new MapaEstacoes();
        mapa.Guardar(1, 2, "7891000100011");
        mapa.Guardar(2, 1, "7891000100035");
        mapa.Guardar(2, 4, "7891000100059");
        mapa.Guardar(3, 5, "7891000100066");

        mapa.Exibir();

        MostrarBusca(mapa, "7891000100059");
        MostrarBusca(mapa, "0000000000000");
    }
}
