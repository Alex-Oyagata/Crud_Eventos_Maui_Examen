using SQLite;
using Crud_Eventos_Maui_Prueba.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Crud_Eventos_Maui_Prueba.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public DatabaseService()
        {
        }

        async Task Init()
        {
            if (_database is not null)
                return;

            var dbPath = Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "Eventos.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<Evento>();
        }

        public async Task<List<Evento>> GetEventosAsync()
        {
            await Init();
            return await _database.Table<Evento>().ToListAsync();
        }

        public async Task<int> SaveEventoAsync(Evento item)
        {
            await Init();
            if (item.Id != 0)
                return await _database.UpdateAsync(item);
            else
                return await _database.InsertAsync(item);
        }

        public async Task<int> DeleteEventoAsync(Evento item)
        {
            await Init();
            return await _database.DeleteAsync(item);
        }
    }
}
