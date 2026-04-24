using Robot_;

public class Hackeado : IComportamento
{
    public void Probabilidade(Robot robot)
    {
        Console.WriteLine("HaCkEaDO");
        robot.Comportamento = new Hackeado();
    }
}