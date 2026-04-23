public class Hackeado : IComportamento
{
    public IComportamento Probabilidade()
    {
        Console.WriteLine("HaCkEaDO");
        return new Hackeado();
    }
}