public class WindowsFactory : IFactory
{
    public IBotao Create()
    {
        Console.WriteLine("Windows botao criado com sucesso");
        return new WindowsBotao();
    }

    public ICheckbox CreateCheck()
    {
        Console.WriteLine("Windows checkbox criado com sucesso");
        return new WindowsCheck();
    }
}