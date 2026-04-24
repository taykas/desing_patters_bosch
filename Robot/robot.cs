
namespace Robot_;

public class Robot(IComportamento comportamento)
{
    public IComportamento Comportamento {get;set;} = comportamento;
    public void Agir()
    {
        Comportamento.Probabilidade(this);
    }
}