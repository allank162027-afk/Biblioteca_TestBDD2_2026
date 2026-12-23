
using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Biblioteca.Services;

public class InventarioService
{
    private readonly ConexionDB _conexion = new();

    public async Task<List<Libro>> ObtenerInventarioAsync()
    {
        var libros = new List<Libro>();

        const string query = @"
            SELECT
                L.ID,
                L.NOMBRE_LIBRO,
                COUNT(E.ID) AS TOTAL_EJEMPLARES,
                SUM(CASE WHEN E.ESTADO = 'DISPONIBLE'
                    THEN 1 ELSE 0 END) AS DISPONIBLES,
                SUM(CASE WHEN E.ESTADO = 'PRESTADO'
                    THEN 1 ELSE 0 END) AS PRESTADOS
            FROM LIBROS L
            LEFT JOIN EJEMPLARES E ON L.ID = E.ID_LIBRO
            GROUP BY L.ID, L.NOMBRE_LIBRO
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
                NombreLibro = reader.GetString(1),
                TotalEjemplares = reader.GetInt32(2),
                Disponibles = reader.GetInt32(3),
                Prestados = reader.GetInt32(4)
            });
        }

        return libros;
    }

    public async Task AgregarEjemplarAsync(int idLibro, string codigo)
    {
        const string query = @"
            INSERT INTO EJEMPLAR (ID_LIBRO, CODIGO, ESTADO)
            VALUES (@IdLibro, @Codigo, 'DISPONIBLE');";

        await using var connection = _conexion.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@IdLibro", idLibro);
        command.Parameters.AddWithValue("@Codigo", codigo);

        await command.ExecuteNonQueryAsync();
    }
}
