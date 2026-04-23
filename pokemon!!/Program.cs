using Doke.Pokemon;
using Doke.Pokedex;
using Doke.Pokedex.Enum;
using System.Security;
using System.Runtime.InteropServices;

Pokemon pirimpiro = new Pokemon("pirimpiro", 220, PokemonType.Fairy, [
    new Attack(
        "Uau",
        20,
        PokemonType.Fairy
    ),
    new Attack(
        "Epa!",
        10,
        PokemonType.Fairy
    ),
    new Attack(
        "Bam",
        20,
        PokemonType.Flying
    ),
    new Attack(
        "Uiu",
        20,
        PokemonType.Psychic
    ),
    new Attack(
        "Damn",
        70,
        PokemonType.Fairy
    )
]);

Pokemon telecopim = new Pokemon("telecopim", 150, PokemonType.Dark, [
    new Attack(
        "Piew",
        50,
        PokemonType.Steel
    ),
    new Attack(
        "Pow",
        10,
        PokemonType.Dark
    ),
    new Attack(
        "Shiing",
        20,
        PokemonType.Dark
    ),
    new Attack(
        "Ai",
        20,
        PokemonType.Psychic
    ),
    new Attack(
        "Pah",
        35,
        PokemonType.Fairy
    )
]);

Pokemon ditto = new Pokemon(
    "Ditto",
    0,
    PokemonType.Normal,
    [
        new Attack(
            "Transform",
            0,
            PokemonType.Psychic
        )
    ]
);


Console.WriteLine(new string('=',40) + "Poke Battle!" + new string('=',40));

static Pokemon Batalha(Pokemon pokemon_base, Pokemon ditto)
{
    ditto = new Pokemon(
        pokemon_base.PokemonName,
        pokemon_base.Hp,
        pokemon_base.pokemonType,
        pokemon_base.PokemonAttack
    );

    return ditto;
}

while (true)
{
    
}

// while(true)
// {
//     if(pirimpiro.Hp <= 0 || telecopim.Hp <= 0) break;

//     int num = Random.Shared.Next(0,4);

//     // pegando os ataques
//     Attack ataque_pimpiro = pirimpiro.PokemonAttack[num];
//     Attack ataque_telecopim = telecopim.PokemonAttack[num];

//     // pegando o dano multiplicador
//     var tipoDoAtaque_pimpiro = ataque_pimpiro.Type;
//     var tipoDoPokemonAtacado_pimpiro = telecopim.pokemonType;

//     var tipoDoAtaque_telecopim = ataque_telecopim.Type;
//     var tipoDoPokemonAtacado_telecopim = pirimpiro.pokemonType;

//     // resultado multiplicador
//     float multiplicador_pimpiro = Multiplier.GetMultiplier(tipoDoAtaque_pimpiro, tipoDoPokemonAtacado_pimpiro);
//     float multiplicador_telecopim = Multiplier.GetMultiplier(tipoDoAtaque_telecopim, tipoDoPokemonAtacado_telecopim);

//     // resultado dano
//     var danoQueSeraCausado_pimpiro = ataque_pimpiro.Damage * multiplicador_pimpiro;
//     var danoQueSeraCausado_telecopim = ataque_telecopim.Damage * multiplicador_telecopim;

//     pirimpiro.Hp -= - danoQueSeraCausado_telecopim;;
//     telecopim.Hp -= danoQueSeraCausado_pimpiro;

//     Console.WriteLine(
//         $"{telecopim.PokemonName,-20} {pirimpiro.PokemonName,-20} \n" +
//         $"Used: {ataque_telecopim.Name,-14} Used: {ataque_pimpiro.Name,-13} \n" +
//         $"Hp: {telecopim.Hp,-16} Hp: {pirimpiro.Hp,-15}\n"
//     );

// }


