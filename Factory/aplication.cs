public class Aplication(IFactory factory, string escolha)
{
    private IFactory Factory = factory;

    public void AplicationCreate()
    {
        Factory.Create();
        Factory.CreateCheck();
    }
}