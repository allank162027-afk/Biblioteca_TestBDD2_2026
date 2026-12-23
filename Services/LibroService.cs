using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Biblioteca.Services;

public class LibroService
{
    private readonly ConexionDB _conexion = new();

    public async Task<List<Libro>> ObtenerLibrosAsync()
    {
        var libros = new List<Libro>();

        const string query = @"
    SELECT
        L.ID,
        L.ID_EDITORIAL,
        L.ID_GENERO,
        L.NOMBRE_LIBRO,
        L.[AÑO_PUBLICADO],
        E.NOMBRE_EDITORIAL,
        G.NOMBRE_GENERO
    FROM LIBROS L
    INNER JOIN EDITORIAL E
        ON L.ID_EDITORIAL = E.ID
    INNER JOIN GENERO G
        ON L.ID_GENERO = G.ID
    ORDER BY L.NOMBRE_LIBRO;";

        await using var connection = _conexion.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            libros.Add(new Libro
            {
                ID = reader.GetInt32(0),
                ID_EDITORIAL = reader.GetInt32(1),
                ID_GENERO = reader.GetInt32(2),
                NOMBRE_LIBRO = reader.GetString(3),
                AÑO_PUBLICADO = reader.GetInt32(4),
                NombreEditorial = reader.GetString(5),
                NombreGenero = reader.GetString(6)
            });
        }

        return libros;
    }
    public async Task AgregarLibroAsync(Libro libro)
    {
        const string query = @"
            INSERT INTO LIBROS
            (ID_EDITORIAL, ID_GENERO, NOMBRE_LIBRO, [AÑO_PUBLICADO])
            VALUES
            (@Editorial, @Genero, @Nombre, @Anio);";

        await using var connection = _conexion.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Editorial", libro.ID_EDITORIAL);
        command.Parameters.AddWithValue("@Genero", libro.ID_GENERO);
        command.Parameters.AddWithValue("@Nombre", libro.NOMBRE_LIBRO);
        command.Parameters.AddWithValue("@Anio", libro.AÑO_PUBLICADO);

        object value = await command.ExecuteNonQueryAsync();
    }

    public async Task ActualizarLibro(Libro libro)
    {
        const string query = @"
            UPDATE LIBROS
            SET
                ID_EDITORIAL = @Editorial,
                ID_GENERO = @Genero,
                NOMBRE_LIBRO = @Nombre,
                [AÑO_PUBLICADO] = @Anio
            WHERE ID = @ID;";

        await using var connection = _conexion.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@ID", libro.ID);
        command.Parameters.AddWithValue("@Editorial", libro.ID_EDITORIAL);
        command.Parameters.AddWithValue("@Genero", libro.ID_GENERO);
        command.Parameters.AddWithValue("@Nombre", libro.NOMBRE_LIBRO);
        command.Parameters.AddWithValue("@Anio", libro.AÑO_PUBLICADO);

        object value = await command.ExecuteNonQueryAsync();
    }

    public async Task EliminarLibroAsync(int id)
    {
        const string query = @"
            DELETE FROM LIBROS
            WHERE ID = @ID;";

        await using var connection = _conexion.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@ID", id);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<Editorial>> ObtenerEditorialesAsync()
{
    var editoriales = new List<Editorial>();

    const string query = @"
        SELECT ID, NOMBRE_EDITORIAL
        FROM EDITORIAL
        ORDER BY NOMBRE_EDITORIAL;";

    await using var connection = _conexion.GetConnection();
    await connection.OpenAsync();

    await using var command = new SqlCommand(query, connection);
    await using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        editoriales.Add(new Editorial
        {
            ID = reader.GetInt32(0),
            NOMBRE_EDITORIAL = reader.GetString(1)
        });
    }

    return editoriales;
}

public async Task<List<Genero>> ObtenerGenerosAsync()
{
    var generos = new List<Genero>();

    const string query = @"
        SELECT ID, NOMBRE_GENERO, DESCRIPCION
        FROM GENERO
        ORDER BY NOMBRE_GENERO;";

    await using var connection = _conexion.GetConnection();
    await connection.OpenAsync();

    await using var command = new SqlCommand(query, connection);
    await using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        generos.Add(new Genero
        {
            ID = reader.GetInt32(0),
            NOMBRE_GENERO = reader.GetString(1),
            DESCRIPCION = reader.IsDBNull(2)
                ? ""
                : reader.GetString(2)
        });
    }

    return generos;
}
}