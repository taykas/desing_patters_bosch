public class Caminhando : IComportamento
{
    public IComportamento Probabilidade()
    {
        Console.WriteLine("Caminhando...");
        
        int num = Random.Shared.Next(0, 100);


        if(num > 5 && num <= 20)
            return new Combate();
        else if(num <= 5)
            return new Hackeado();
        else
            return new Caminhando();
    }
    
}