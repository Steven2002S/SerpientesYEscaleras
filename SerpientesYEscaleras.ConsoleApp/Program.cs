using SerpientesYEscaleras.Core;

namespace SerpientesYEscaleras.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        MostrarBienvenida();

        var nombres = SolicitarJugadores();
        var jugadores = nombres.Select(n => new Jugador(n)).ToList();

        var serpientes = new Dictionary<int, int>
        {
            { 16, 6 }, { 47, 26 }, { 49, 11 }, { 56, 53 }, { 62, 19 },
            { 64, 60 }, { 87, 24 }, { 93, 73 }, { 95, 75 }, { 98, 78 }
        };

        var escaleras = new Dictionary<int, int>
        {
            { 2, 38 }, { 7, 14 }, { 8, 31 }, { 15, 26 }, { 21, 42 },
            { 28, 84 }, { 36, 44 }, { 51, 67 }, { 71, 91 }, { 78, 98 }
        };

        var tablero = new Tablero(100, serpientes, escaleras);
        var dado = new Dado();
        var juego = new Juego(tablero, jugadores, dado);

        EjecutarJuego(juego);
    }

    static void EjecutarJuego(Juego juego)
    {
        while (!juego.EstaTerminado())
        {
            var jugadorActual = juego.ObtenerJugadorActual();
            Console.WriteLine($"\nTurno de {jugadorActual.Nombre} (casilla {jugadorActual.Posicion}) - Presiona ENTER para lanzar el dado...");
            Console.ReadLine();

            var resultado = juego.JugarTurno();
            MostrarResultado(resultado);
        }

        var ganador = juego.ObtenerGanador();
        if (ganador != null)
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine($"¡¡{ganador.Nombre} ha ganado el juego!!");
            Console.WriteLine(new string('=', 50));
        }
    }

    static void MostrarResultado(ResultadoTurno resultado)
    {
        Console.WriteLine($"   Dado: {resultado.ValorDado}");

        if (resultado.NoSeMueve)
        {
            Console.WriteLine($"   Necesita exactamente {100 - resultado.PosicionAnterior} para ganar. Se queda en casilla {resultado.PosicionAnterior}.");
            return;
        }

        Console.WriteLine($"   Movimiento: casilla {resultado.PosicionAnterior} -> casilla {resultado.PosicionNueva}");

        if (!string.IsNullOrEmpty(resultado.Evento))
        {
            Console.WriteLine($"   {resultado.Evento}");
        }

        if (resultado.Gano)
        {
            Console.WriteLine($"   ¡Llegó a la casilla 100!");
        }
    }

    static void MostrarBienvenida()
    {
        Console.WriteLine(new string('=', 50));
        Console.WriteLine("   SERPIENTES Y ESCALERAS");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine();
    }

    static List<string> SolicitarJugadores()
    {
        Console.Write("¿Cuántos jugadores? (2-4): ");
        if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad < 2)
        {
            cantidad = 2;
        }
        else if (cantidad > 4)
        {
            cantidad = 4;
        }

        var nombres = new List<string>();
        for (int i = 1; i <= cantidad; i++)
        {
            Console.Write($"Nombre del Jugador {i}: ");
            string? nombre = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                nombre = $"Jugador {i}";
            }
            nombres.Add(nombre);
        }

        return nombres;
    }
}
