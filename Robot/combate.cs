public class Combate : IComportamento
{
     public IComportamento Probabilidade()
    {
        Console.WriteLine("Combate...");

        int num = Random.Shared.Next(0, 100);

        if(num <= 5)
            return new Hackeado();
        else
            return new Combate();
    }
}