namespace SerpientesYEscaleras.Core;

public class Juego
{
    private readonly Tablero _tablero;
    private readonly List<Jugador> _jugadores;
    private readonly IDado _dado;
    private Jugador? _ganador;
    private int _turnoActual;

    public Juego(Tablero tablero, List<Jugador> jugadores, IDado dado)
    {
        _tablero = tablero ?? throw new ArgumentNullException(nameof(tablero));
        _jugadores = jugadores ?? throw new ArgumentNullException(nameof(jugadores));
        _dado = dado ?? throw new ArgumentNullException(nameof(dado));

        if (_jugadores.Count == 0)
        {
            throw new ArgumentException("Se requiere al menos un jugador.", nameof(jugadores));
        }

        if (_jugadores.Any(j => j == null))
        {
            throw new ArgumentException("La lista de jugadores no puede contener elementos nulos.", nameof(jugadores));
        }

        _ganador = null;
        _turnoActual = 0;
    }

    public ResultadoTurno JugarTurno()
    {
        if (_ganador != null)
        {
            throw new InvalidOperationException("El juego ya terminó.");
        }

        var jugador = _jugadores[_turnoActual];
        int valorDado = _dado.Lanzar();
        int posicionAnterior = jugador.Posicion;
        int posicionCalculada = posicionAnterior + valorDado;

        if (!_tablero.EsPosicionValida(posicionCalculada))
        {
            AvanzarTurno();
            return new ResultadoTurno(
                jugador.Nombre,
                valorDado,
                posicionAnterior,
                posicionAnterior,
                false,
                true,
                null
            );
        }

        int posicionFinal = _tablero.ObtenerDestino(posicionCalculada);
        jugador.MoverA(posicionFinal);

        string? evento = null;
        if (posicionFinal < posicionCalculada)
        {
            evento = $"Serpiente: Baja de casilla {posicionCalculada} a casilla {posicionFinal}";
        }
        else if (posicionFinal > posicionCalculada)
        {
            evento = $"Escalera: Sube de casilla {posicionCalculada} a casilla {posicionFinal}";
        }

        bool gano = _tablero.EsCasillaFinal(posicionFinal);
        if (gano)
        {
            _ganador = jugador;
        }

        AvanzarTurno();

        return new ResultadoTurno(
            jugador.Nombre,
            valorDado,
            posicionAnterior,
            posicionFinal,
            gano,
            false,
            evento
        );
    }

    private void AvanzarTurno()
    {
        _turnoActual = (_turnoActual + 1) % _jugadores.Count;
    }

    public bool EstaTerminado()
    {
        return _ganador != null;
    }

    public Jugador? ObtenerGanador()
    {
        return _ganador;
    }

    public Jugador ObtenerJugadorActual()
    {
        return _jugadores[_turnoActual];
    }
}
