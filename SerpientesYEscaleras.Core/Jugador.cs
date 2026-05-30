namespace SerpientesYEscaleras.Core;

public class Jugador
{
    private const int PosicionInicial = 1;

    public string Nombre { get; }
    public int Posicion { get; private set; }

    public Jugador(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del jugador es obligatorio.", nameof(nombre));
        }

        Nombre = nombre;
        Posicion = PosicionInicial;
    }

    public void MoverA(int casilla)
    {
        if (casilla < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(casilla), "La casilla debe ser mayor o igual a 1.");
        }

        Posicion = casilla;
    }
}
