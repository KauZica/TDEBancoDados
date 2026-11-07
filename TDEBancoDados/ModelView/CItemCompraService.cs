
using SQLite;
using SQLApp.Model;
using SQLApp.Dados;

namespace SQLApp.ModelView
{
    public class CItemCompraService
    {
        private SQLiteAsyncConnection _db;

        public async Task Init()
        {
            if (_db != null)
                return;

            _db = BancoDados.Conexao();

            await _db.CreateTableAsync<CItemCompra>();
        }

        public async Task<int> InsertItemCompra(CItemCompra item)
        {
            await Init();
            return await _db.InsertAsync(item);
        }

        public async Task<int> UpdateItemCompra(CItemCompra item)
        {
            await Init();
            return await _db.UpdateAsync(item);
        }

        public async Task<int> DeleteItemCompra(CItemCompra item)
        {
            await Init();
            return await _db.DeleteAsync(item);
        }

        public async Task<List<CItemCompra>> GetItensCompra()
        {
            await Init();
            return await _db.Table<CItemCompra>().ToListAsync();
        }

        public async Task<List<CItemCompra>> ConsultarID(int id)
        {
            await Init();

            return await _db.Table<CItemCompra>()
                .Where(i => i.Id == id)
                .ToListAsync();
        }

        public async Task<List<CItemCompra>> ConsultarCompra(int codigoCompra)
        {
            await Init();

            return await _db.Table<CItemCompra>()
                .Where(i => i.CodigoCompra == codigoCompra)
                .ToListAsync();
        }

        public async Task<List<CItemCompra>> ConsultarProduto(int codigoProduto)
        {
            await Init();

            return await _db.Table<CItemCompra>()
                .Where(i => i.CodigoProduto == codigoProduto)
                .ToListAsync();
        }
    }
}
