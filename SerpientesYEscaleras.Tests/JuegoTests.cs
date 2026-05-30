using System;
using System.Collections.Generic;
using SerpientesYEscaleras.Core;
using Xunit;

namespace SerpientesYEscaleras.Tests;

public class DadoDeterminista : IDado
{
    private readonly int[] _valores;
    private int _indice;

    public DadoDeterminista(params int[] valores)
    {
        _valores = valores;
        _indice = 0;
    }

    public int Lanzar()
    {
        int valor = _valores[_indice];
        _indice = (_indice + 1) % _valores.Length;
        return valor;
    }
}

public class JuegoTests
{
    [Fact]
    public void JugarTurno_MuevePosicionYGana_SiLlegaExactoAlFinal()
    {
        var tablero = new Tablero(100);
        var jugador = new Jugador("Carlos");
        jugador.MoverA(97);
        var dado = new DadoDeterminista(3);
        
        var juego = new Juego(tablero, new List<Jugador> { jugador }, dado);
        var resultado = juego.JugarTurno();

        Assert.Equal(100, resultado.PosicionNueva);
        Assert.True(resultado.Gano);
        Assert.True(juego.EstaTerminado());
        Assert.Equal(jugador, juego.ObtenerGanador());
    }

    [Fact]
    public void JugarTurno_NoMueve_SiPasaDelFinal()
    {
        var tablero = new Tablero(100);
        var jugador = new Jugador("Carlos");
        jugador.MoverA(97);
        var dado = new DadoDeterminista(4);
        
        var juego = new Juego(tablero, new List<Jugador> { jugador }, dado);
        var resultado = juego.JugarTurno();

        Assert.Equal(97, resultado.PosicionNueva);
        Assert.True(resultado.NoSeMueve);
        Assert.False(resultado.Gano);
    }

    [Fact]
    public void JugarTurno_MueveTokenSegunDado_DesdeInicio()
    {
        var tablero = new Tablero(100);
        var jugador = new Jugador("Ana");
        var dado = new DadoDeterminista(3);

        var juego = new Juego(tablero, new List<Jugador> { jugador }, dado);
        var resultado = juego.JugarTurno();

        Assert.Equal(1, resultado.PosicionAnterior);
        Assert.Equal(4, resultado.PosicionNueva);
    }

    [Fact]
    public void JugarTurno_AcumulaMovimientos_DesdeInicio()
    {
        var tablero = new Tablero(100);
        var jugador = new Jugador("Ana");
        var dado = new DadoDeterminista(3, 4);

        var juego = new Juego(tablero, new List<Jugador> { jugador }, dado);
        juego.JugarTurno();
        var resultado = juego.JugarTurno();

        Assert.Equal(4, resultado.PosicionAnterior);
        Assert.Equal(8, resultado.PosicionNueva);
    }

    [Fact]
    public void JugarTurno_MueveSegunResultadoDeDado()
    {
        var tablero = new Tablero(100);
        var jugador = new Jugador("Ana");
        var dado = new DadoDeterminista(4);

        var juego = new Juego(tablero, new List<Jugador> { jugador }, dado);
        var resultado = juego.JugarTurno();

        Assert.Equal(4, resultado.ValorDado);
        Assert.Equal(5, resultado.PosicionNueva);
    }
}
