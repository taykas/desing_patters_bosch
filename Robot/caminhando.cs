using Robot_;

public class Caminhando : IComportamento
{
    public void Probabilidade(Robot robot)
    {
        Console.WriteLine("Caminhando...");
        
        int num = Random.Shared.Next(0, 100);


        if(num > 5 && num <= 20)
            robot.Comportamento = new Combate();
        else if(num <= 5)
            robot.Comportamento = new Hackeado();
        else
            robot.Comportamento = new Caminhando();
    }
    
}