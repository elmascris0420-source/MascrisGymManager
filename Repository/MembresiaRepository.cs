using MascrisGymManager.Database;
using MascrisGymManager.Models;
using System.Globalization;

namespace MascrisGymManager.Repository;

public class MembresiaRepository
{
    private readonly DatabaseConnection _database;

    public MembresiaRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public void Registrar(Membresia membresia)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Membresias
            (NombrePlan, Precio, DuracionDias, Descripcion)
            VALUES (@nombre, @precio, @dias, @descripcion)";

        command.Parameters.AddWithValue("@nombre", membresia.NombrePlan);
        command.Parameters.AddWithValue("@precio", membresia.Precio.ToString(CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("@dias", membresia.DuracionDias);
        command.Parameters.AddWithValue("@descripcion", membresia.Descripcion);

        command.ExecuteNonQuery();
    }

    public List<Membresia> Listar()
    {
        var lista = new List<Membresia>();

        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Membresias";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Membresia
            {
                Id = reader.GetInt32(0),
                NombrePlan = reader.GetString(1),
                Precio = decimal.Parse(reader.GetString(2), CultureInfo.InvariantCulture),
                DuracionDias = reader.GetInt32(3),
                Descripcion = reader.IsDBNull(4) ? "" : reader.GetString(4)
            });
        }

        return lista;
    }

    public bool Actualizar(Membresia membresia)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Membresias SET
                NombrePlan = @nombre,
                Precio = @precio,
                DuracionDias = @dias,
                Descripcion = @descripcion
            WHERE Id = @id";

        command.Parameters.AddWithValue("@id", membresia.Id);
        command.Parameters.AddWithValue("@nombre", membresia.NombrePlan);
        command.Parameters.AddWithValue("@precio", membresia.Precio.ToString(CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("@dias", membresia.DuracionDias);
        command.Parameters.AddWithValue("@descripcion", membresia.Descripcion);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Membresias WHERE Id = @id";

        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() > 0;
    }
}