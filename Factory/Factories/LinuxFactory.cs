public class LinuxFactory : IFactory
{
    public IBotao Create()
    {
        Console.WriteLine("Botao Linux criado com sucesso");
        return new LinuxBotao();
    }

    public ICheckbox CreateCheck()
    {
        Console.WriteLine("Checkbox Linux criado com sucesso");
        return new LinuxCheckbox();
    }
}