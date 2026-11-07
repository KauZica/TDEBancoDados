
using SQLite;
using SQLApp.Model;
using SQLApp.Dados;

namespace SQLApp.ModelView
{
    public class CCompraService
    {
        private SQLiteAsyncConnection _db;

        public async Task Init()
        {
            if (_db != null)
                return;

            _db = BancoDados.Conexao();

            await _db.CreateTableAsync<CCompra>();
        }

        public async Task<int> InsertCompra(CCompra c)
        {
            await Init();
            return await _db.InsertAsync(c);
        }

        public async Task<int> UpdateCompra(CCompra c)
        {
            await Init();
            return await _db.UpdateAsync(c);
        }

        public async Task<int> DeleteCompra(CCompra c)
        {
            await Init();
            return await _db.DeleteAsync(c);
        }

        public async Task<List<CCompra>> GetCompras()
        {
            await Init();
            return await _db.Table<CCompra>().ToListAsync();
        }

        public async Task<List<CCompra>> ConsultarID(int id)
        {
            await Init();

            return await _db.Table<CCompra>()
                .Where(c => c.Id == id)
                .ToListAsync();
        }

        public async Task<List<CCompra>> ConsultarCliente(int codigoCliente)
        {
            await Init();

            return await _db.Table<CCompra>()
                .Where(c => c.CodigoCliente == codigoCliente)
                .ToListAsync();
        }
    }
}
