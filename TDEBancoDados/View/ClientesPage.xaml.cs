
using SQLApp.Model;
using SQLApp.ModelView;
using System.Collections.ObjectModel;

namespace SQLApp.View;

public partial class ClientesPage : ContentPage
{
    CClienteService _clienteService;

    ObservableCollection<CCliente> _ListaClientes =
        new ObservableCollection<CCliente>();

    public ClientesPage()
    {
        InitializeComponent();

        _clienteService = new CClienteService();

        lvListaClientes.ItemsSource = _ListaClientes;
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
            _ListaClientes.Clear();

            List<CCliente> clientes = await _clienteService.GetClientes();

            string busca = sbBuscaCliente.Text ?? "";

            if (!string.IsNullOrWhiteSpace(busca))
                clientes = clientes.Where(c =>
                    c.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase)).ToList();

            if (pkOrdem.SelectedIndex == 0)
                clientes = clientes.OrderBy(c => c.Nome).ToList();
            else if (pkOrdem.SelectedIndex == 1)
                clientes = clientes.OrderByDescending(c => c.Nome).ToList();

            clientes.ForEach(c => _ListaClientes.Add(c));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
        finally
        {
            rvListaClientes.IsRefreshing = false;
        }
    }

    private void btLimpar_Clicked(object sender, EventArgs e)
    {
        txID.Text = "";
        txNome.Text = "";
        txRG.Text = "";
        txTelefone.Text = "";

        lvListaClientes.SelectedItem = null;
        txNome.Focus();
    }

    private bool ValidarCampos()
    {
        if (string.IsNullOrWhiteSpace(txNome.Text) ||
            string.IsNullOrWhiteSpace(txRG.Text) ||
            string.IsNullOrWhiteSpace(txTelefone.Text))
        {
            return false;
        }

        return true;
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        if (!ValidarCampos())
        {
            await DisplayAlertAsync("Erro", "Preencha nome, RG e telefone.", "OK");
            return;
        }

        CCliente c = new CCliente
        {
            Nome = txNome.Text.Trim(),
            RG = txRG.Text.Trim(),
            Telefone = txTelefone.Text.Trim()
        };

        try
        {
            await _clienteService.InsertCliente(c);

            await DisplayAlertAsync("Sucesso", "Cliente incluído com sucesso.", "OK");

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
            List<CCliente> clientes = await _clienteService.ConsultarID(id.ToString());

            CCliente c = clientes.FirstOrDefault(p => p.Id == id);

            if (c == null)
            {
                await DisplayAlertAsync("Erro", "Cliente não encontrado.", "OK");
                return;
            }

            txID.Text = c.Id.ToString();
            txNome.Text = c.Nome;
            txRG.Text = c.RG;
            txTelefone.Text = c.Telefone;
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

        if (!ValidarCampos())
        {
            await DisplayAlertAsync("Erro", "Preencha nome, RG e telefone.", "OK");
            return;
        }

        CCliente c = new CCliente
        {
            Id = id,
            Nome = txNome.Text.Trim(),
            RG = txRG.Text.Trim(),
            Telefone = txTelefone.Text.Trim()
        };

        try
        {
            int resultado = await _clienteService.UpdateCliente(c);

            if (resultado == 0)
            {
                await DisplayAlertAsync("Erro", "Cliente não encontrado.", "OK");
                return;
            }

            await DisplayAlertAsync("Sucesso", "Cliente alterado com sucesso.", "OK");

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
            "Excluir", "Deseja excluir este cliente?", "Sim", "Não");

        if (!confirmar)
            return;

        try
        {
            CCliente c = new CCliente { Id = id };

            int resultado = await _clienteService.DeleteCliente(c);

            if (resultado == 0)
            {
                await DisplayAlertAsync("Erro", "Cliente não encontrado.", "OK");
                return;
            }

            await DisplayAlertAsync("Sucesso", "Cliente excluído com sucesso.", "OK");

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

    private async void sbBuscaCliente_TextChanged(object sender, TextChangedEventArgs e)
    {
        await AtualizarLista();
    }

    private async void rvListaClientes_Refreshing(object sender, EventArgs e)
    {
        await AtualizarLista();
    }

    private void lvListaClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        CCliente c = e.CurrentSelection.FirstOrDefault() as CCliente;

        if (c != null)
        {
            txID.Text = c.Id.ToString();
            txNome.Text = c.Nome;
            txRG.Text = c.RG;
            txTelefone.Text = c.Telefone;
        }
    }
}
