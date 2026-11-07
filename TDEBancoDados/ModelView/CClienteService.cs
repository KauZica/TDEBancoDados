
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using SQLite;
using SQLApp.Model;
using SQLApp.Dados;

namespace SQLApp.ModelView
{
    public class CClienteService
    {
        private SQLiteAsyncConnection _db;

        private IEnumerable<CCliente> _clientes;

        public ObservableCollection<CCliente> ClientesFiltrados { get; private set; }

        public CClienteService()
        {

        }

        public async Task Init()
        {
            if (_db != null)
                return;

            _db = BancoDados.Conexao();

            await _db.CreateTableAsync<CCliente>();
        }

        public async Task<int> InsertCliente(CCliente c)
        {
            await Init();
            return await _db.InsertAsync(c);
        }

        public async Task<int> UpdateCliente(CCliente c)
        {
            await Init();
            return await _db.UpdateAsync(c);
        }

        public async Task<int> DeleteCliente(CCliente c)
        {
            await Init();

            await _db.CreateTableAsync<CCompra>();

            List<CCompra> compras = await _db.Table<CCompra>().ToListAsync();

            bool possuiCompras = compras.Any(compra => compra.CodigoCliente == c.Id);

            if (possuiCompras)
            {
                throw new Exception("Não é possível excluir este cliente porque ele possui compras cadastradas.");
            }

            return await _db.DeleteAsync(c);
        }



        public async Task<List<CCliente>> GetClientes()
        {
            await Init();
            return await _db.Table<CCliente>().ToListAsync();
        }

        public async Task<List<CCliente>> ConsultarID(string query)
        {
            await Init();

            string sql = "SELECT * FROM CCliente WHERE CAST(Id AS TEXT) LIKE ?";
            return await _db.QueryAsync<CCliente>(sql, $"%{query}%");
        }

        public async Task<List<CCliente>> ConsultarNome(string query)
        {
            await Init();

            string sql = "SELECT * FROM CCliente WHERE Nome LIKE ?";
            return await _db.QueryAsync<CCliente>(sql, $"%{query}%");
        }

        public async Task OdernarPorNome(bool crescente = true)
        {
            await Init();

            _clientes = await GetClientes();

            var ordenadas = crescente
                ? _clientes.OrderBy(c => c.Nome).ToList()
                : _clientes.OrderByDescending(c => c.Nome).ToList();

            ClientesFiltrados = new ObservableCollection<CCliente>(ordenadas);
        }
    }
}
