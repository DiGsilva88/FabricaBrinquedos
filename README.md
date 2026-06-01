
PROJECTO FABRICA DE BRINQUEDOS — PADRÃO FACTORY

DESCRIÇÃO
---------
Este projecto demonstra a implementação do padrão de design
Factory Method em C#, usando uma fábrica de brinquedos como exemplo.

Uma fábrica de brinquedos produz diferentes tipos de brinquedos,
como ursos de peluche, carros telecomandados e bonecas.
Cada brinquedo tem características próprias, mas todos partilham
uma estrutura comum — a capacidade de se mover e emitir um som.


O QUE É O FACTORY PATTERN?
---------------------------
É um padrão de design que centraliza a criação de objectos
numa única classe (a Fábrica), evitando o uso directo de "new"
no código principal.

Sem Factory:
  IBrinquedo b1 = new UrsoPeluche();         → código principal conhece todas as classes
  IBrinquedo b2 = new CarroTelecomandado();  → difícil de manter e expandir
  IBrinquedo b3 = new Boneca();

Com Factory:
  IBrinquedo b1 = fabrica.CriarBrinquedo("urso");   → código principal só conhece a fábrica
  IBrinquedo b2 = fabrica.CriarBrinquedo("carro");  → fácil de manter e expandir
  IBrinquedo b3 = fabrica.CriarBrinquedo("boneca");


OBJECTIVOS DO PADRÃO
--------------------
  1. Centralizar a criação de objectos numa única classe
  2. Evitar o uso directo de "new" no código principal
  3. Facilitar a adição de novos tipos de brinquedos
  4. Separar a lógica de criação da lógica de utilização


ESTRUTURA DO PROJECTO
---------------------
  FabricaBrinquedos/
    IBrinquedo.cs             → interface comum a todos os brinquedos
    UrsoPeluche.cs            → brinquedo concreto
    CarroTelecomandado.cs     → brinquedo concreto
    Boneca.cs                 → brinquedo concreto
    FabricaBrinquedos.cs      → a fábrica (Factory)
    Program.cs                → programa principal


PASSOS PARA IMPLEMENTAR
------------------------

  PASSO 1 — Criar a interface IBrinquedo
  ---------------------------------------
  Definir o contrato comum a todos os brinquedos.
  Todos os brinquedos devem implementar estes métodos:
    - Mover()
    - EmitirSom()

  Ficheiro: IBrinquedo.cs
  -----------------------
  public interface IBrinquedo
  {
      void Mover();
      void EmitirSom();
  }


  PASSO 2 — Criar os brinquedos concretos
  ----------------------------------------
  Cada brinquedo implementa a interface IBrinquedo
  com o seu próprio comportamento.

  Ficheiro: UrsoPeluche.cs
  ------------------------
  public class UrsoPeluche : IBrinquedo
  {
      public void Mover()     { Console.WriteLine("O urso balança os braços."); }
      public void EmitirSom() { Console.WriteLine("O urso diz: Grrrr!"); }
  }

  Ficheiro: CarroTelecomandado.cs
  --------------------------------
  public class CarroTelecomandado : IBrinquedo
  {
      public void Mover()     { Console.WriteLine("O carro avança a alta velocidade."); }
      public void EmitirSom() { Console.WriteLine("O carro faz: Vroooom!"); }
  }

  Ficheiro: Boneca.cs
  -------------------
  public class Boneca : IBrinquedo
  {
      public void Mover()     { Console.WriteLine("A boneca mexe os braços e as pernas."); }
      public void EmitirSom() { Console.WriteLine("A boneca diz: Mamã!"); }
  }


  PASSO 3 — Criar a Fábrica (Factory)
  -------------------------------------
  A fábrica é o coração do padrão.
  Recebe o tipo de brinquedo e devolve o objecto correcto.
  É o único lugar do código onde existe "new".

  Ficheiro: FabricaBrinquedos.cs
  ------------------------------
  public class FabricaBrinquedos
  {
      public IBrinquedo CriarBrinquedo(string tipo)
      {
          switch (tipo.ToLower())
          {
              case "urso":   return new UrsoPeluche();
              case "carro":  return new CarroTelecomandado();
              case "boneca": return new Boneca();
              default: throw new ArgumentException("Tipo desconhecido: " + tipo);
          }
      }
  }


  PASSO 4 — Usar a fábrica no Program.cs
  ----------------------------------------
  O programa principal nunca usa "new" directamente.
  Pede sempre os objectos à fábrica.

  Ficheiro: Program.cs
  --------------------
  FabricaBrinquedos fabrica = new FabricaBrinquedos();

  IBrinquedo urso   = fabrica.CriarBrinquedo("urso");
  IBrinquedo carro  = fabrica.CriarBrinquedo("carro");
  IBrinquedo boneca = fabrica.CriarBrinquedo("boneca");

  urso.Mover();
  urso.EmitirSom();

  carro.Mover();
  carro.EmitirSom();

  boneca.Mover();
  boneca.EmitirSom();


  PASSO 5 — Adicionar um novo brinquedo (expansão)
  --------------------------------------------------
  Para adicionar um novo brinquedo (ex: Robot):
    1. Criar ficheiro Robot.cs que implementa IBrinquedo
    2. Adicionar "case robot" na FabricaBrinquedos
    3. O Program.cs não precisa de ser alterado!

  public class Robot : IBrinquedo
  {
      public void Mover()     { Console.WriteLine("O robot anda em bípede."); }
      public void EmitirSom() { Console.WriteLine("O robot diz: Beep boop!"); }
  }


COMO EXECUTAR O PROJECTO
-------------------------
  Requisitos:
    - Visual Studio 2019 ou superior
    - .NET 6.0 ou superior

  Passos:
    1. Abrir o Visual Studio
    2. Criar novo projecto Console App com o nome FabricaBrinquedos
    3. Criar os ficheiros pela ordem indicada acima
    4. Pressionar F5 para executar

  Resultado esperado no terminal:
    O urso de peluche balança os braços.
    O urso de peluche diz: Grrrr!
    O carro telecomandado avança a alta velocidade.
    O carro telecomandado faz: Vroooom!
    A boneca mexe os braços e as pernas.
    A boneca diz: Mamã!


FLUXO DO PADRÃO
---------------
  Program.cs
      |
      |  fabrica.CriarBrinquedo("urso")
      v
  FabricaBrinquedos         <- único lugar com "new"
      |-- "urso"   -> new UrsoPeluche()
      |-- "carro"  -> new CarroTelecomandado()
      |-- "boneca" -> new Boneca()
               |
               v
           IBrinquedo        <- todos falam a mesma língua
           .Mover()
           .EmitirSom()


DIFERENÇA ENTRE SINGLETON E FACTORY
-------------------------------------
  Singleton  → garante que só existe UM objecto de uma classe
  Factory    → centraliza a CRIAÇÃO de vários tipos de objectos


AUTOR
-----
  Projecto criado para aprendizagem de Design Patterns em C#.

=====================================================
