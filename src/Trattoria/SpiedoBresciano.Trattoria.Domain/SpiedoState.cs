namespace SpiedoBresciano.Trattoria.Domain;

public enum SpiedoState
{
    Created = 0,
    Assembled = 1,
    Accesso = 2, // rotisserie running
    Sospeso = 3, // suspended due to an unexpected issue
    Terminato = 4
}
