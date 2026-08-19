namespace ApiVideojuegos.Domain.Entities;

public class Videojuego
{
    public int Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Plataforma { get; private set; } = string.Empty;
    public string Genero { get; private set; } = string.Empty;
    public decimal Precio { get; private set; }
    public DateTime FechaLanzamiento { get; private set; }
    public bool IsDeleted { get; private set; } = false; 

    private Videojuego() { }

    public Videojuego(string titulo, string plataforma, string genero, decimal precio, DateTime fechaLanzamiento)
    {
        ActualizarInformacion(titulo, plataforma, genero, precio, fechaLanzamiento);
    }

    public void ActualizarInformacion(string titulo, string plataforma, string genero, decimal precio, DateTime fechaLanzamiento)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título es obligatorio.");

        if (precio < 0)
            throw new ArgumentException("El precio no puede ser negativo.");

        Titulo = titulo;
        Plataforma = plataforma;
        Genero = genero;
        Precio = precio;
        FechaLanzamiento = fechaLanzamiento;
    }

    public void MarcarComoEliminado()
    {
        IsDeleted = true;
    }
}