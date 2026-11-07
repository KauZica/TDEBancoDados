
using SQLite;
using SQLApp.Model;
using SQLApp.Dados;

namespace SQLApp.ModelView
{
    public class CProdutoService
    {
        private SQLiteAsyncConnection _db;

        public async Task Init()
        {
            if (_db != null)
                return;

            _db = BancoDados.Conexao();

            await _db.CreateTableAsync<CProduto>();
        }

        public async Task<int> InsertProduto(CProduto p)
        {
            await Init();
            return await _db.InsertAsync(p);
        }

        public async Task<int> UpdateProduto(CProduto p)
        {
            await Init();
            return await _db.UpdateAsync(p);
        }

        public async Task<int> DeleteProduto(CProduto p)
        {
            await Init();

            await _db.CreateTableAsync<CItemCompra>();

            List<CItemCompra> itens = await _db.Table<CItemCompra>().ToListAsync();

            bool possuiCompras = itens.Any(item => item.CodigoProduto == p.Id);

            if (possuiCompras)
            {
                throw new Exception("Não é possível excluir este produto porque ele está vinculado a uma compra.");
            }

            return await _db.DeleteAsync(p);
        }

        public async Task<List<CProduto>> GetProdutos()
        {
            await Init();
            return await _db.Table<CProduto>().ToListAsync();
        }

        public async Task<List<CProduto>> ConsultarID(int id)
        {
            await Init();

            return await _db.Table<CProduto>()
                .Where(p => p.Id == id)
                .ToListAsync();
        }

        public async Task<List<CProduto>> ConsultarNome(string nome)
        {
            await Init();

            return await _db.QueryAsync<CProduto>(
                "SELECT * FROM CProduto WHERE Nome LIKE ?",
                $"%{nome}%");
        }
    }
}
