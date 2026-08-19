namespace ApiVideojuegos.Application.DTOs;

public record VideojuegoReadDto(
    int Id,
    string Titulo,
    string Plataforma,
    string Genero,
    decimal Precio,
    DateTime FechaLanzamiento
);

public record CreateVideojuegoDto(
    string Titulo,
    string Plataforma,
    string Genero,
    decimal Precio,
    DateTime FechaLanzamiento
);

public record UpdateVideojuegoDto(
    string Titulo,
    string Plataforma,
    string Genero,
    decimal Precio,
    DateTime FechaLanzamiento
);