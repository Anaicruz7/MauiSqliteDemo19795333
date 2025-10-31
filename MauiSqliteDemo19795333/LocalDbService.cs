using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MauiSqliteDemo19795333
{
    public class LocalDbService
    {
        private const string DB_NAME = "demo_local_db.db3";
        private readonly SQLiteAsyncConnection _connection;


        public LocalDbService()
        {
            _connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, DB_NAME));

            //indica al sistema que crea la tabla de nuestro contexto
            _connection.CreateTableAsync<Clientes>();
        }
        //metodo para alista regisros de nuestra tabla
        public async Task<List<Clientes>> GetClientesAsync()
        {
            return await _connection.Table<Clientes>().ToListAsync();
            
        }
        //metodo para listar los registros por id
        public async Task<Clientes> GetById(int id)
        {
            return await _connection.Table<Clientes>().Where(x => x.Id == id).FirstOrDefaultAsync();
        }

       ///METODO PARA CREAR REGISTROS
       
        public async Task Create(Clientes clientes)
        {
            await _connection.InsertAsync(clientes);
        }

        //metodo para actualizar 
        public async Task Update(Clientes clientes)
        {
            await _connection.UpdateAsync(clientes);
        }

        //metodo para eliminar 
        public async Task Delete(Clientes clientes)
        {
            await _connection.DeleteAsync(clientes);
        }
    }
}
