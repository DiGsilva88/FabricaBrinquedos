// =====================================================
// BRINQUEDO CONCRETO — Boneca
// =====================================================
public class Boneca : FabricaBrinquedos.Brinquedo
{
    public void Mover()
    {
        Console.WriteLine("A boneca mexe os braços e as pernas.");
    }

    public void EmitirSom()
    {
        Console.WriteLine("A boneca diz: Mamã!");
    }
}