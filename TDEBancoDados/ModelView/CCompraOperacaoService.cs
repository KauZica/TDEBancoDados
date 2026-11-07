
using SQLite;
using SQLApp.Dados;
using SQLApp.Model;

namespace SQLApp.ModelView
{
    public class CCompraOperacaoService
    {
        private SQLiteAsyncConnection _db;

        public async Task Init()
        {
            if (_db != null)
                return;

            _db = BancoDados.Conexao();

            await _db.CreateTableAsync<CCliente>();
            await _db.CreateTableAsync<CProduto>();
            await _db.CreateTableAsync<CCompra>();
            await _db.CreateTableAsync<CItemCompra>();
        }

        public async Task SalvarCompra(CCompra compra, List<CItemCompraTela> itens)
        {
            await Init();

            await _db.RunInTransactionAsync(banco =>
            {
                CCliente cliente = banco.Find<CCliente>(compra.CodigoCliente);

                if (cliente == null)
                    throw new Exception("Cliente não encontrado.");

                if (itens.Count == 0)
                    throw new Exception("Adicione pelo menos um produto.");

                if (compra.Id > 0)
                {
                    CCompra anterior = banco.Find<CCompra>(compra.Id);

                    if (anterior == null)
                        throw new Exception("Compra não encontrada.");

                    var itensAntigos = banco.Table<CItemCompra>()
                        .Where(i => i.CodigoCompra == compra.Id)
                        .ToList();

                    foreach (var item in itensAntigos)
                    {
                        CProduto produto = banco.Find<CProduto>(item.CodigoProduto);

                        if (produto == null)
                            throw new Exception("Produto da compra não encontrado.");

                        produto.Estoque += item.Quantidade;
                        banco.Update(produto);
                        banco.Delete(item);
                    }
                }

                double total = 0;

                foreach (var item in itens)
                {
                    if (item.Quantidade <= 0)
                        throw new Exception("Quantidade inválida.");

                    CProduto produto = banco.Find<CProduto>(item.CodigoProduto);

                    if (produto == null)
                        throw new Exception("Produto não encontrado.");

                    if (produto.Estoque < item.Quantidade)
                        throw new Exception("Estoque insuficiente: " + produto.Nome);
                    if (!double.IsFinite(item.Preco) || item.Preco <= 0)
                        throw new Exception("Preço inválido.");

                    item.ValorParcial = Math.Round(item.Preco * item.Quantidade, 2);

                    produto.Estoque -= item.Quantidade;
                    banco.Update(produto);

                    total += item.ValorParcial;
                }

                compra.ValorTotal = Math.Round(total, 2);

                if (compra.Id == 0)
                    banco.Insert(compra);
                else
                    banco.Update(compra);

                foreach (var item in itens)
                {
                    CItemCompra novoItem = new CItemCompra
                    {
                        CodigoCompra = compra.Id,
                        CodigoProduto = item.CodigoProduto,
                        Quantidade = item.Quantidade,
                        ValorParcial = item.ValorParcial
                    };

                    banco.Insert(novoItem);
                }
            });
        }

        public async Task ExcluirCompra(int id)
        {
            await Init();

            await _db.RunInTransactionAsync(banco =>
            {
                CCompra compra = banco.Find<CCompra>(id);

                if (compra == null)
                    throw new Exception("Compra não encontrada.");

                var itens = banco.Table<CItemCompra>()
                    .Where(i => i.CodigoCompra == id)
                    .ToList();

                foreach (var item in itens)
                {
                    CProduto produto = banco.Find<CProduto>(item.CodigoProduto);

                    if (produto == null)
                        throw new Exception("Produto não encontrado.");

                    produto.Estoque += item.Quantidade;
                    banco.Update(produto);
                    banco.Delete(item);
                }

                banco.Delete(compra);
            });
        }
    }
}
