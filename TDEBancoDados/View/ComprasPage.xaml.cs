
using SQLApp.Model;
using SQLApp.ModelView;
using System.Collections.ObjectModel;

namespace SQLApp.View;

public partial class ComprasPage : ContentPage
{
    CClienteService _clienteService = new CClienteService();
    CProdutoService _produtoService = new CProdutoService();
    CCompraService _compraService = new CCompraService();
    CItemCompraService _itemService = new CItemCompraService();
    CCompraOperacaoService _operacaoService = new CCompraOperacaoService();

    ObservableCollection<CItemCompraTela> _ListaItens =
        new ObservableCollection<CItemCompraTela>();

    ObservableCollection<CCompra> _ListaCompras =
        new ObservableCollection<CCompra>();

    CItemCompraTela _itemSelecionado;
    Border _bordaSelecionada;

    public ComprasPage()
    {
        InitializeComponent();

        BindableLayout.SetItemsSource(lvItens, _ListaItens);
        BindableLayout.SetItemsSource(lvCompras, _ListaCompras);
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await CarregarDados();
    }

    private async Task CarregarDados()
    {
        try
        {
            pkCliente.ItemsSource = await _clienteService.GetClientes();
            pkProduto.ItemsSource = await _produtoService.GetProdutos();

            await AtualizarCompras();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async Task AtualizarCompras()
    {
        _ListaCompras.Clear();

        List<CCompra> compras = await _compraService.GetCompras();

        foreach (CCompra compra in compras)
            _ListaCompras.Add(compra);
    }

    private void AtualizarTotal()
    {
        double total = _ListaItens.Sum(i => i.ValorParcial);
        lbTotal.Text = $"Total: R$ {total:F2}";
    }

    private void LimparSelecao()
    {
        if (_bordaSelecionada != null)
            _bordaSelecionada.Stroke = Color.FromArgb("#E2E8F0");

        _bordaSelecionada = null;
        _itemSelecionado = null;
    }

    private void btLimpar_Clicked(object sender, EventArgs e)
    {
        txID.Text = "";
        txQuantidade.Text = "";
        dtCompra.Date = DateTime.Today;

        pkCliente.SelectedItem = null;
        pkProduto.SelectedItem = null;

        LimparSelecao();
        _ListaItens.Clear();

        AtualizarTotal();
    }

    private void pkProduto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txQuantidade.Text = "";
    }

    private async void btAdicionar_Clicked(object sender, EventArgs e)
    {
        CProduto produto = pkProduto.SelectedItem as CProduto;

        if (produto == null)
        {
            await DisplayAlertAsync("Erro", "Selecione um produto.", "OK");
            return;
        }

        if (!int.TryParse(txQuantidade.Text, out int quantidade) || quantidade <= 0)
        {
            await DisplayAlertAsync("Erro", "Digite uma quantidade válida.", "OK");
            return;
        }

        try
        {
            List<CProduto> produtos = await _produtoService.ConsultarID(produto.Id);
            CProduto produtoAtual = produtos.FirstOrDefault();

            if (produtoAtual == null)
            {
                await DisplayAlertAsync("Erro", "Produto não encontrado.", "OK");
                return;
            }

            CItemCompraTela existente = _ListaItens
                .FirstOrDefault(i => i.CodigoProduto == produto.Id);

            int quantidadeTotal = quantidade;

            if (existente != null)
                quantidadeTotal += existente.Quantidade;

            int estoqueDisponivel = produtoAtual.Estoque;

            if (int.TryParse(txID.Text, out int codigoCompra) && codigoCompra > 0)
            {
                List<CItemCompra> itensSalvos =
                    await _itemService.ConsultarCompra(codigoCompra);

                estoqueDisponivel += itensSalvos
                    .Where(i => i.CodigoProduto == produto.Id)
                    .Sum(i => i.Quantidade);
            }

            if (quantidadeTotal > estoqueDisponivel)
            {
                await DisplayAlertAsync(
                    "Erro",
                    $"Estoque disponível: {estoqueDisponivel}. Quantidade solicitada: {quantidadeTotal}.",
                    "OK");
                return;
            }

            if (existente != null)
            {
                if (_itemSelecionado == existente)
                    LimparSelecao();

                _ListaItens.Remove(existente);
            }

            CItemCompraTela item = new CItemCompraTela
            {
                CodigoProduto = produtoAtual.Id,
                Nome = produtoAtual.Nome,
                Quantidade = quantidadeTotal,
                Preco = produtoAtual.Preco,
                ValorParcial = Math.Round(produtoAtual.Preco * quantidadeTotal, 2)
            };

            _ListaItens.Add(item);

            txQuantidade.Text = "";
            AtualizarTotal();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private void Item_Tapped(object sender, TappedEventArgs e)
    {
        if (sender is Border borda &&
            borda.BindingContext is CItemCompraTela item)
        {
            LimparSelecao();

            _itemSelecionado = item;
            _bordaSelecionada = borda;
            borda.Stroke = Color.FromArgb("#2563EB");
        }
    }

    private async void btRemover_Clicked(object sender, EventArgs e)
    {
        if (_itemSelecionado == null)
        {
            await DisplayAlertAsync("Erro", "Selecione um item da lista.", "OK");
            return;
        }

        CItemCompraTela item = _itemSelecionado;

        LimparSelecao();
        _ListaItens.Remove(item);

        AtualizarTotal();
    }

    private async void btSalvar_Clicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(txID.Text))
        {
            await DisplayAlertAsync("Erro", "Use Alterar para modificar uma compra.", "OK");
            return;
        }

        await GravarCompra(false);
    }

    private async void btAlterar_Clicked(object sender, EventArgs e)
    {
        if (!int.TryParse(txID.Text, out int id) || id <= 0)
        {
            await DisplayAlertAsync("Erro", "Selecione uma compra para alterar.", "OK");
            return;
        }

        await GravarCompra(true);
    }

    private async Task GravarCompra(bool alterar)
    {
        CCliente cliente = pkCliente.SelectedItem as CCliente;

        if (cliente == null)
        {
            await DisplayAlertAsync("Erro", "Selecione um cliente.", "OK");
            return;
        }

        if (_ListaItens.Count == 0)
        {
            await DisplayAlertAsync("Erro", "Adicione pelo menos um produto.", "OK");
            return;
        }

        int id = 0;

        if (alterar)
        {
            if (!int.TryParse(txID.Text, out id) || id <= 0)
            {
                await DisplayAlertAsync("Erro", "ID da compra inválido.", "OK");
                return;
            }
        }

        CCompra compra = new CCompra
        {
            Id = id,
            DataCompra = dtCompra.Date ?? DateTime.Today,
            CodigoCliente = cliente.Id,
            ValorTotal = _ListaItens.Sum(i => i.ValorParcial)
        };

        try
        {
            await _operacaoService.SalvarCompra(compra, _ListaItens.ToList());

            string mensagem = alterar
                ? "Compra alterada com sucesso."
                : "Compra salva com sucesso.";

            await DisplayAlertAsync("Sucesso", mensagem, "OK");

            btLimpar_Clicked(this, EventArgs.Empty);
            await CarregarDados();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async Task ConsultarCompra(int id)
    {
        try
        {
            List<CCompra> compras = await _compraService.ConsultarID(id);
            CCompra compra = compras.FirstOrDefault();

            if (compra == null)
            {
                await DisplayAlertAsync("Erro", "Compra não encontrada.", "OK");
                return;
            }

            List<CCliente> clientes = await _clienteService.GetClientes();
            List<CProduto> produtos = await _produtoService.GetProdutos();
            List<CItemCompra> itens = await _itemService.ConsultarCompra(id);

            txID.Text = compra.Id.ToString();
            dtCompra.Date = compra.DataCompra;

            pkCliente.ItemsSource = clientes;

            CCliente cliente = clientes.FirstOrDefault(
                c => c.Id == compra.CodigoCliente);

            if (cliente == null)
            {
                await DisplayAlertAsync("Erro",
                    "O cliente desta compra não foi encontrado.",
                    "OK");
                pkCliente.SelectedItem = null;
            }
            else
            {
                pkCliente.SelectedItem = cliente;
            }

            LimparSelecao();
            _ListaItens.Clear();

            foreach (CItemCompra item in itens)
            {
                CProduto produto = produtos.FirstOrDefault(
                    p => p.Id == item.CodigoProduto);

                double preco = item.Quantidade > 0
                    ? item.ValorParcial / item.Quantidade
                    : 0;

                CItemCompraTela itemTela = new CItemCompraTela
                {
                    CodigoProduto = item.CodigoProduto,
                    Nome = produto != null ? produto.Nome : "Produto não encontrado",
                    Quantidade = item.Quantidade,
                    Preco = preco,
                    ValorParcial = item.ValorParcial
                };

                _ListaItens.Add(itemTela);
            }

            AtualizarTotal();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }


    private async void btConsultar_Clicked(object sender, EventArgs e)
    {
        if (!int.TryParse(txID.Text, out int id) || id <= 0)
        {
            await DisplayAlertAsync("Erro", "Digite um ID válido.", "OK");
            return;
        }

        await ConsultarCompra(id);
    }

    private async void Compra_Tapped(object sender, TappedEventArgs e)
    {
        if (sender is Border borda &&
            borda.BindingContext is CCompra compra)
        {
            await ConsultarCompra(compra.Id);
        }
    }

    private async void btExcluir_Clicked(object sender, EventArgs e)
    {
        if (!int.TryParse(txID.Text, out int id) || id <= 0)
        {
            await DisplayAlertAsync("Erro", "Selecione uma compra.", "OK");
            return;
        }

        bool confirmar = await DisplayAlertAsync(
            "Excluir", "Deseja excluir esta compra?", "Sim", "Não");

        if (!confirmar)
            return;

        try
        {
            await _operacaoService.ExcluirCompra(id);

            await DisplayAlertAsync("Sucesso", "Compra excluída com sucesso.", "OK");

            btLimpar_Clicked(sender, e);
            await CarregarDados();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }
}
