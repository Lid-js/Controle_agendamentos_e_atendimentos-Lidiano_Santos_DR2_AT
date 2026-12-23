namespace lidiano_santos_DR2_AT.Resolucoes.Exe09;

public static class ValidadorCodigo
{
    public static bool TryValidarCodigo(string texto, out string codigoValido)
    {
        codigoValido = "";

        if (texto == null)
        {
            return false;
        }

        string limpo = texto.Trim();
        if (limpo.Length != 13)
        {
            return false;
        }

        foreach (char c in limpo)
        {
            if (!char.IsDigit(c))
            {
                return false;
            }
        }

        codigoValido = limpo;
        return true;
    }
}
