using System;
using System.Collections.Generic;
using SerpientesYEscaleras.Core;
using Xunit;

namespace SerpientesYEscaleras.Tests;

public class TableroTests
{
    [Fact]
    public void ObtenerDestino_RetornaColaDeSerpiente_CuandoCaeEnCabeza()
    {
        var serpientes = new Dictionary<int, int> { { 14, 7 } };
        var tablero = new Tablero(100, serpientes: serpientes);
        
        Assert.Equal(7, tablero.ObtenerDestino(14));
    }

    [Fact]
    public void ObtenerDestino_RetornaCimaDeEscalera_CuandoCaeEnBase()
    {
        var escaleras = new Dictionary<int, int> { { 5, 25 } };
        var tablero = new Tablero(100, escaleras: escaleras);
        
        Assert.Equal(25, tablero.ObtenerDestino(5));
    }

    [Fact]
    public void Constructor_LanzaExcepcion_SiHayConflictoSerpienteEscalera()
    {
        var serpientes = new Dictionary<int, int> { { 10, 5 } };
        var escaleras = new Dictionary<int, int> { { 10, 20 } };
        
        Assert.Throws<ArgumentException>(() => new Tablero(100, serpientes, escaleras));
    }

    [Fact]
    public void EsCasillaFinal_RetornaVerdadero_ParaCasilla100()
    {
        var tablero = new Tablero(100);
        Assert.True(tablero.EsCasillaFinal(100));
        Assert.False(tablero.EsCasillaFinal(99));
    }
}
