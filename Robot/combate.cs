using Robot_;

public class Combate : IComportamento
{
     public void Probabilidade(Robot robot)
    {
        Console.WriteLine("Combate...");

        int num = Random.Shared.Next(0, 100);

        if(num <= 5)
            robot.Comportamento = new Hackeado();
        else
            robot.Comportamento = new Combate();
    }
}