
namespace Biblioteca.Models;

public class Libro
{
    // Información básica del/los libro/s
    public int ID { get; set; }
    public int ID_EDITORIAL { get; set; }
    public int ID_GENERO { get; set; }
    public string NOMBRE_LIBRO { get; set; } = "";
    public int AÑO_PUBLICADO { get; set; }

    // Esto lo usa el inventario para mostrar la cantidad de ejemplares y su estado
    public string NombreLibro { get; set; } = "";
    public int TotalEjemplares { get; set; }
    public int Disponibles { get; set; }
    public int Prestados { get; set; }

    public string NombreEditorial { get; set; } = "";
    public string NombreGenero { get; set; } = "";
}

