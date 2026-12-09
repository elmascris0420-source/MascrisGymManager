using MascrisGymManager.Database;
using MascrisGymManager.Models;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace MascrisGymManager.Repository;

public class MiembroRepository
{
    private readonly DatabaseConnection _database;

    public MiembroRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public void Registrar(Miembro miembro)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Miembros
            (Nombre, Apellido, Telefono, Correo,
             FechaRegistro, MembresiaId)
            VALUES
            (@nombre, @apellido, @telefono, @correo,
             @fecha, @membresia)";

        AgregarParametros(command, miembro);

        command.ExecuteNonQuery();
    }

    public List<Miembro> Listar()
    {
        var lista = new List<Miembro>();

        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM Miembros";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Miembro
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Apellido = reader.GetString(2),
                Telefono = reader.IsDBNull(3) ? "" : reader.GetString(3),
                Correo = reader.IsDBNull(4) ? "" : reader.GetString(4),
                FechaRegistro = DateTime.Parse(
                    reader.GetString(5),
                    CultureInfo.InvariantCulture),
                MembresiaId = reader.GetInt32(6)
            });
        }

        return lista;
    }

    public bool Actualizar(Miembro miembro)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Miembros SET
                Nombre = @nombre,
                Apellido = @apellido,
                Telefono = @telefono,
                Correo = @correo,
                FechaRegistro = @fecha,
                MembresiaId = @membresia
            WHERE Id = @id";

        AgregarParametros(command, miembro);

        command.Parameters.AddWithValue("@id", miembro.Id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Miembros WHERE Id = @id";

        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() > 0;
    }

    private void AgregarParametros(
        SqliteCommand command, Miembro miembro)
    {
        command.Parameters.AddWithValue("@nombre", miembro.Nombre);
        command.Parameters.AddWithValue("@apellido", miembro.Apellido);
        command.Parameters.AddWithValue("@telefono", miembro.Telefono);
        command.Parameters.AddWithValue("@correo", miembro.Correo);
        command.Parameters.AddWithValue("@fecha",
            miembro.FechaRegistro.ToString("yyyy-MM-dd",
                CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("@membresia", miembro.MembresiaId);
    }
}