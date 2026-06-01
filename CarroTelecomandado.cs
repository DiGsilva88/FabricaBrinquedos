using FabricaBrinquedos;
using System;
using System.Collections.Generic;
using System.Text;
// =====================================================
// BRINQUEDO CONCRETO — Carro Telecomandado
// =====================================================
public class CarroTelecomandado :Brinquedo
{
    public void Mover()
    {
        Console.WriteLine("O carro telecomandado avança a alta velocidade.");
    }

    public void EmitirSom()
    {
        Console.WriteLine("O carro telecomandado faz: Vroooom!");
    }
}