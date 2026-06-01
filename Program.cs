using FabricaBrinquedos;
using System;

class Program
{
    static void Main(string[] args)
    {
        // =====================================================
        // Criar a fábrica — único ponto de criação
        // =====================================================
        Fabrica fabrica = new Fabrica();


        // =====================================================
        // Pedir brinquedos à fábrica — SEM usar "new" directamente
        // =====================================================
        Brinquedo urso = fabrica.CriarBrinquedo("urso");
        Brinquedo carro = fabrica.CriarBrinquedo("carro");
        Brinquedo boneca = fabrica.CriarBrinquedo("boneca");


        // =====================================================
        // Usar os brinquedos — todos têm os mesmos métodos
        // =====================================================

        urso.Mover();      // O urso de peluche balança os braços.
        urso.EmitirSom();  // O urso de peluche diz: Grrrr!

        carro.Mover();     // O carro telecomandado avança a alta velocidade.
        carro.EmitirSom(); // O carro telecomandado faz: Vroooom!

        boneca.Mover();     // A boneca mexe os braços e as pernas.
        boneca.EmitirSom(); // A boneca diz: Mamã!

        Console.ReadKey();
    }
}



//Program.cs
//    │
//    │  fabrica.CriarBrinquedo("urso")
//    ▼
//FabricaBrinquedos         ← único lugar com "new"
//    ├── "urso"   → new UrsoPeluche()
//    ├── "carro"  → new CarroTelecomandado()
//    └── "boneca" → new Boneca()
//          │
//          ▼
//      IBrinquedo            ← todos falam a mesma língua
//      .Mover()
//      .EmitirSom()