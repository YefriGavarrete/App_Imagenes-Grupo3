using First_App_Imagenes.Models;
using SQLite;

namespace First_App_Imagenes.Data;

public class PersonasDatabase
{
    private SQLiteAsyncConnection? _database;

    private async Task InicializarAsync()
    {
        if (_database is not null)
            return;

        string ruta = Path.Combine(FileSystem.AppDataDirectory, "personas.db3");
        _database = new SQLiteAsyncConnection(ruta);
        await _database.CreateTableAsync<Personas>();
    }

    public async Task<List<Personas>> ObtenerPersonasAsync()
    {
        await InicializarAsync();
        return await _database!.Table<Personas>().ToListAsync();
    }

    public async Task<int> GuardarPersonaAsync(Personas persona)
    {
        await InicializarAsync();
        return persona.Id != 0
            ? await _database!.UpdateAsync(persona)
            : await _database!.InsertAsync(persona);
    }

    public async Task<int> EliminarPersonaAsync(Personas persona)
    {
        await InicializarAsync();
        return await _database!.DeleteAsync(persona);
    }
}
