
using Robot_;

var robo = new Robot(new Caminhando());
for(int i = 0; i < 20; i++)
{
    Console.Write($"[{i + 1}] [Robô] ");
    robo.Agir();
    Thread.Sleep(500);
}