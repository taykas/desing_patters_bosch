public class MacFactory : IFactory
{
    public IBotao Create()
    {
        Console.WriteLine("Mac botao criado com sucesso");
        return new MacBotao();
    }

    public ICheckbox CreateCheck()
    {
        Console.WriteLine("Mac checkbox criado com sucesso");
        return new MacCheck();
    }
}