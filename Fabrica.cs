// =====================================================
// FACTORY — a fábrica central de brinquedos
// =====================================================
// É AQUI que está o padrão Factory
// Centraliza toda a lógica de criação
// O código principal nunca usa "new" directamente
using FabricaBrinquedos;

public class Fabrica
{
    // =====================================================
    // Método Factory — decide qual objecto criar
    // =====================================================
    // Recebe o tipo como texto e devolve o brinquedo certo
    // Se quiser adicionar novo brinquedo, só mexe AQUI
    public Brinquedo CriarBrinquedo(string tipo)
    {
        // Compara o tipo pedido e cria o objecto correcto

        switch (tipo.ToLower())
        {
            case "urso":
                return new UrsoPeluche();        // cria urso

            case "carro":
                return new CarroTelecomandado(); // cria carro

            case "boneca":
                return new Boneca();             // cria boneca

            default:
                // Tipo desconhecido — lança erro informativo
                throw new ArgumentException("Tipo de brinquedo desconhecido: " + tipo);
        }
    }
}