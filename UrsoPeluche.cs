using System;
using System.Collections.Generic;
using System.Text;

namespace FabricaBrinquedos
{
    // =====================================================
    // BRINQUEDO CONCRETO — Urso de Peluche
    // =====================================================
    // Implementa a interface IBrinquedo com comportamento próprio
    public class UrsoPeluche : Brinquedo
    {
        public void Mover()
        {
            Console.WriteLine("O urso de peluche balança os braços.");
        }

        public void EmitirSom()
        {
            Console.WriteLine("O urso de peluche diz: Grrrr!");
        }
    }
}       