using System;

namespace AgenteReflejoSimple
{
    public enum Jugada
    {
        Piedra = 1,
        Papel = 2,
        Tijera = 3
    }

    public class AgenteReflejo
    {
        public Jugada Reaccionar(Jugada percepcionOponente)
        {
            switch (percepcionOponente)
            {
                case Jugada.Piedra:
                    return Jugada.Papel;
                case Jugada.Papel:
                    return Jugada.Tijera;
                case Jugada.Tijera:
                    return Jugada.Piedra;
                default:
                    return Jugada.Piedra;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var agente = new AgenteReflejo();
            var random = new Random();

            Console.WriteLine("JUEGO: PIEDRA, PAPEL O TIJERA)");
            Console.WriteLine("Opciones: [1] Piedra | [2] Papel | [3] Tijera | [0] Salir\n");
            Jugada jugadaAgente = (Jugada)random.Next(1, 4);

            while (true)
            {
                Console.Write("Tu jugada: ");
                string? input = Console.ReadLine();

                if (input == "0") break;

                if (!int.TryParse(input, out int opcion) || opcion < 1 || opcion > 3)
                {
                    Console.WriteLine("Opcion no valida. Intenta de nuevo.\n");
                    continue;
                }

                Jugada jugadaUsuario = (Jugada)opcion;

                Console.WriteLine($"-> Tu elegiste: {jugadaUsuario}");
                Console.WriteLine($"-> Agente jugo: {jugadaAgente}");

                DeterminarGanador(jugadaUsuario, jugadaAgente);
                jugadaAgente = agente.Reaccionar(jugadaUsuario);
                Console.WriteLine("--------------------------------------------------");
            }

            Console.WriteLine("Partida terminada.");
        }

        static void DeterminarGanador(Jugada usuario, Jugada agente)
        {
            if (usuario == agente)
            {
                Console.WriteLine("Resultado: ¡Empate!\n");
            }
            else if ((usuario == Jugada.Piedra && agente == Jugada.Tijera) ||
                     (usuario == Jugada.Papel && agente == Jugada.Piedra) ||
                     (usuario == Jugada.Tijera && agente == Jugada.Papel))
            {
                Console.WriteLine("Resultado: ¡Ganaste esta ronda!\n");
            }
            else
            {
                Console.WriteLine("Resultado: ¡El agente gana esta ronda!\n");
            }
        }
    }
}