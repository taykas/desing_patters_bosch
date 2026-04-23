

namespace Robot_;

public class Robot(IComportamento comportamento)
{
    public IComportamento Comportamento {get;set;} = comportamento;
    public IComportamento Agir()
    {
        return  new Caminhando();
    }
}