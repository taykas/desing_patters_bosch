namespace Doke.Pokemon;
using Doke.Pokedex;
using Doke.Pokedex.Enum;

public class Pokemon(string pokemonName, float hp, PokemonType type, List<Attack> attacks)
{
    public string PokemonName {get;set;} = pokemonName;
    public float Hp {get;set;} = hp;
    public PokemonType pokemonType = type;
    public List<Attack> PokemonAttack = attacks;
}