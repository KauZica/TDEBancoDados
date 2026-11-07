
using SQLApp.Model;
using SQLApp.ModelView;
using System.Collections.ObjectModel;
using System.Globalization;

namespace SQLApp.View;

public partial class ProdutosPage : ContentPage
{
    CProdutoService _produtoService;

    ObservableCollection<CProduto> _ListaProdutos =
        new ObservableCollection<CProduto>();

    public ProdutosPage()
    {
        InitializeComponent();

        _produtoService = new CProdutoService();

        lvListaProdutos.ItemsSource = _ListaProdutos;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await AtualizarLista();
    }

    private async Task AtualizarLista()
    {
        try
        {
            _ListaProdutos.Clear();

            List<CProduto> produtos = await _produtoService.GetProdutos();

            string busca = sbBuscaProduto.Text ?? "";

            if (!string.IsNullOrWhiteSpace(busca))
                produtos = produtos.Where(p =>
                    p.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase)).ToList();

            if (pkOrdem.SelectedIndex == 0)
                produtos = produtos.OrderBy(p => p.Nome).ToList();
            else if (pkOrdem.SelectedIndex == 1)
                produtos = produtos.OrderByDescending(p => p.Nome).ToList();

            produtos.ForEach(p => _ListaProdutos.Add(p));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
        finally
        {
            rvListaProdutos.IsRefreshing = false;
        }
    }

    private void btLimpar_Clicked(object sender, EventArgs e)
    {
        txID.Text = "";
        txNome.Text = "";
        txTipo.Text = "";
        txPreco.Text = "";
        txEstoque.Text = "";

        lvListaProdutos.SelectedItem = null;
        txNome.Focus();
    }

    private bool ValidarCampos(out double preco, out int estoque)
    {
        preco = 0;
        estoque = 0;

        if (string.IsNullOrWhiteSpace(txNome.Text) ||
            string.IsNullOrWhiteSpace(txTipo.Text))
            return false;

        string textoPreco = (txPreco.Text ?? "").Trim();

        textoPreco = textoPreco.Replace(",", ".");

        if (!double.TryParse(textoPreco,
            System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.InvariantCulture,
            out preco))
            return false;

        if (!double.IsFinite(preco) || preco <= 0)
            return false;

        if (!int.TryParse(txEstoque.Text, out estoque) || estoque < 0)
            return false;

        return true;
    }


    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        if (!ValidarCampos(out double preco, out int estoque))
        {
            await DisplayAlertAsync("Erro", "Verifique nome, tipo, preço e estoque.", "OK");
            return;
        }

        CProduto p = new CProduto
        {
            Nome = txNome.Text.Trim(),
            Tipo = txTipo.Text.Trim(),
            Preco = preco,
            Estoque = estoque
        };

        try
        {
            await _produtoService.InsertProduto(p);

            await DisplayAlertAsync("Sucesso", "Produto incluído com sucesso.", "OK");

            btLimpar_Clicked(sender, e);
            await AtualizarLista();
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

        try
        {
            List<CProduto> produtos = await _produtoService.ConsultarID(id);

            CProduto p = produtos.FirstOrDefault();

            if (p == null)
            {
                await DisplayAlertAsync("Erro", "Produto não encontrado.", "OK");
                return;
            }

            txID.Text = p.Id.ToString();
            txNome.Text = p.Nome;
            txTipo.Text = p.Tipo;
            txPreco.Text = p.Preco.ToString("F2", CultureInfo.GetCultureInfo("pt-BR"));
            txEstoque.Text = p.Estoque.ToString();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void btAlterar_Clicked(object sender, EventArgs e)
    {
        if (!int.TryParse(txID.Text, out int id) || id <= 0)
        {
            await DisplayAlertAsync("Erro", "Digite um ID válido.", "OK");
            return;
        }

        if (!ValidarCampos(out double preco, out int estoque))
        {
            await DisplayAlertAsync("Erro", "Verifique nome, tipo, preço e estoque.", "OK");
            return;
        }

        CProduto p = new CProduto
        {
            Id = id,
            Nome = txNome.Text.Trim(),
            Tipo = txTipo.Text.Trim(),
            Preco = preco,
            Estoque = estoque
        };

        try
        {
            int resultado = await _produtoService.UpdateProduto(p);

            if (resultado == 0)
            {
                await DisplayAlertAsync("Erro", "Produto não encontrado.", "OK");
                return;
            }

            await DisplayAlertAsync("Sucesso", "Produto alterado com sucesso.", "OK");

            btLimpar_Clicked(sender, e);
            await AtualizarLista();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void btExcluir_Clicked(object sender, EventArgs e)
    {
        if (!int.TryParse(txID.Text, out int id) || id <= 0)
        {
            await DisplayAlertAsync("Erro", "Digite um ID válido.", "OK");
            return;
        }

        bool confirmar = await DisplayAlertAsync(
            "Excluir", "Deseja excluir este produto?", "Sim", "Não");

        if (!confirmar)
            return;

        try
        {
            CProduto p = new CProduto { Id = id };

            int resultado = await _produtoService.DeleteProduto(p);

            if (resultado == 0)
            {
                await DisplayAlertAsync("Erro", "Produto não encontrado.", "OK");
                return;
            }

            await DisplayAlertAsync("Sucesso", "Produto excluído com sucesso.", "OK");

            btLimpar_Clicked(sender, e);
            await AtualizarLista();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void pkOrdem_SelectedIndexChanged(object sender, EventArgs e)
    {
        await AtualizarLista();
    }

    private async void sbBuscaProduto_TextChanged(object sender, TextChangedEventArgs e)
    {
        await AtualizarLista();
    }

    private async void rvListaProdutos_Refreshing(object sender, EventArgs e)
    {
        await AtualizarLista();
    }

    private void lvListaProdutos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        CProduto p = e.CurrentSelection.FirstOrDefault() as CProduto;

        if (p != null)
        {
            txID.Text = p.Id.ToString();
            txNome.Text = p.Nome;
            txTipo.Text = p.Tipo;
            txPreco.Text = p.Preco.ToString("F2", CultureInfo.GetCultureInfo("pt-BR"));
            txEstoque.Text = p.Estoque.ToString();
        }
    }
}
