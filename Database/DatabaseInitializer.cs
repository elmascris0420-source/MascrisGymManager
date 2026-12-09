namespace MascrisGymManager.Database;

public class DatabaseInitializer
{
    private readonly DatabaseConnection _database;

    public DatabaseInitializer(DatabaseConnection database)
    {
        _database = database;
    }

    public void Initialize()
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Membresias (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                NombrePlan TEXT NOT NULL,
                Precio TEXT NOT NULL,
                DuracionDias INTEGER NOT NULL,
                Descripcion TEXT
            );

            CREATE TABLE IF NOT EXISTS Miembros (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Apellido TEXT NOT NULL,
                Telefono TEXT,
                Correo TEXT,
                FechaRegistro TEXT NOT NULL,
                MembresiaId INTEGER NOT NULL,
                FOREIGN KEY (MembresiaId)
                    REFERENCES Membresias(Id)
            );
        ";

        command.ExecuteNonQuery();
    }
}