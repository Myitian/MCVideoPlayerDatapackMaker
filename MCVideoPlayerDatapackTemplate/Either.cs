namespace MCVideoPlayerDatapackTemplate;

public readonly struct Either<TA, TB> where TA : class where TB : class
{
    public TA? A { get; }
    public TB? B { get; }

    public bool HasA => A is not null;
    public bool HasB => B is not null;

    public Either(TA a)
    {
        ArgumentNullException.ThrowIfNull(a);
        A = a;
        B = null;
    }
    public Either(TB b)
    {
        ArgumentNullException.ThrowIfNull(b);
        A = null;
        B = b;
    }
    public Either(TA? a, TB? b)
    {
        if ((a is null) == (b is null))
            throw new ArgumentException("2 null or 2 not null");
        A = a;
        B = b;
    }
    public override string ToString()
        => HasA ? $"<A: {A}>" : $"<B: {B}>";
}