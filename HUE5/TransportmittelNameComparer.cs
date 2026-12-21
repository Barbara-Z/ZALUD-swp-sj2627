public class TransportmittelNameComparer : IComparer<Transportmittel>
{
    public int Compare(Transportmittel? x, Transportmittel? y)
    {
        if (ReferenceEquals(x, y))
        {
            return 0;
        }

        if (x is null)
        {
            return -1;
        }

        if (y is null)
        {
            return 1;
        }

        return StringComparer.OrdinalIgnoreCase.Compare(x.Name, y.Name);
    }
}