namespace SerpientesYEscaleras.Core;

public class Tablero
{
    private readonly int _tamanio;
    private readonly Dictionary<int, int> _serpientes;
    private readonly Dictionary<int, int> _escaleras;

    public Tablero(int tamanio = 100, Dictionary<int, int>? serpientes = null, Dictionary<int, int>? escaleras = null)
    {
        if (tamanio < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(tamanio), "El tamano del tablero debe ser al menos 2.");
        }

        _tamanio = tamanio;
        _serpientes = serpientes != null ? new Dictionary<int, int>(serpientes) : new Dictionary<int, int>();
        _escaleras = escaleras != null ? new Dictionary<int, int>(escaleras) : new Dictionary<int, int>();

        ValidarConexiones();
    }

    private void ValidarConexiones()
    {
        foreach (var serpiente in _serpientes)
        {
            if (_escaleras.ContainsKey(serpiente.Key))
            {
                throw new ArgumentException($"Conflicto: la casilla {serpiente.Key} tiene serpiente y escalera al mismo tiempo.");
            }

            if (serpiente.Value >= serpiente.Key)
            {
                throw new ArgumentException($"Serpiente inválida: la casilla {serpiente.Key} debe bajar, pero va a {serpiente.Value}.");
            }

            if (!EsPosicionValida(serpiente.Key) || !EsPosicionValida(serpiente.Value))
            {
                throw new ArgumentException($"Serpiente fuera de rango: {serpiente.Key} -> {serpiente.Value}.");
            }
        }

        foreach (var escalera in _escaleras)
        {
            if (escalera.Value <= escalera.Key)
            {
                throw new ArgumentException($"Escalera inválida: la casilla {escalera.Key} debe subir, pero va a {escalera.Value}.");
            }

            if (!EsPosicionValida(escalera.Key) || !EsPosicionValida(escalera.Value))
            {
                throw new ArgumentException($"Escalera fuera de rango: {escalera.Key} -> {escalera.Value}.");
            }
        }
    }

    public int ObtenerDestino(int casilla)
    {
        if (_serpientes.TryGetValue(casilla, out int destinoSerpiente))
        {
            return destinoSerpiente;
        }

        if (_escaleras.TryGetValue(casilla, out int destinoEscalera))
        {
            return destinoEscalera;
        }

        return casilla;
    }

    public bool EsPosicionValida(int casilla)
    {
        return casilla >= 1 && casilla <= _tamanio;
    }

    public bool EsCasillaFinal(int casilla)
    {
        return casilla == _tamanio;
    }
}
