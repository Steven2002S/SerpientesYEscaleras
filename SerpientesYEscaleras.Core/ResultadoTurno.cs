namespace SerpientesYEscaleras.Core;

public record ResultadoTurno(
    string NombreJugador,
    int ValorDado,
    int PosicionAnterior,
    int PosicionNueva,
    bool Gano,
    bool NoSeMueve,
    string? Evento);
