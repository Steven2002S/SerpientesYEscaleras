using System;
using SerpientesYEscaleras.Core;
using Xunit;

namespace SerpientesYEscaleras.Tests;

public class JugadorTests
{
    [Fact]
    public void Constructor_LanzaExcepcion_SiNombreEsVacio()
    {
        Assert.Throws<ArgumentException>(() => new Jugador(""));
    }

    [Fact]
    public void Constructor_AsignaPosicionInicialCorrectamente()
    {
        var jugador = new Jugador("Ana");
        Assert.Equal(1, jugador.Posicion);
    }

    [Fact]
    public void MoverA_ActualizaPosicion()
    {
        var jugador = new Jugador("Ana");
        jugador.MoverA(4);
        Assert.Equal(4, jugador.Posicion);
    }
}
