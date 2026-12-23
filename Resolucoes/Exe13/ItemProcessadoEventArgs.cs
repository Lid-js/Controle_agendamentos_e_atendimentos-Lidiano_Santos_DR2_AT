using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe13;

public class ItemProcessadoEventArgs : EventArgs
{
    public ItemProcessadoEventArgs(Servico item)
    {
        Item = item;
        Momento = DateTime.Now;
    }

    public Servico Item { get; }
    public DateTime Momento { get; }
}
