
using SQLApp.Model;
using SQLApp.ModelView;
using System.Collections.ObjectModel;

namespace SQLApp.View;

public partial class NewPage1 : ContentPage
{
    // Instância do serviço de pessoas
    CPessoaService _pessoaService;

    // Lista de pessoas para exibir na tela no componente CollectionView
    ObservableCollection<CPessoa> _ListaPessoas = 
        new ObservableCollection<CPessoa>();

    public NewPage1()
	{
		InitializeComponent();
        
        // Inicializa a instância do serviço de pessoas
        _pessoaService = new CPessoaService();

        // Inicializa a lista de pessoas com os dados do banco de dados
        lvListaPessoas.ItemsSource = _ListaPessoas;
    }

    // Método chamado quando a página é exibida
    protected async override void OnAppearing()
    {
        try
        {
            _ListaPessoas.Clear();
            List<CPessoa> aux = await _pessoaService.GetPessoas();
            aux.ForEach(i => _ListaPessoas.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }


    private async void btConsultar_Clicked(object sender, EventArgs e)
    {
        //  Cria uma nova instância de CPessoa com os dados do formulário
        CPessoa p = new CPessoa();

        // Valida se o campo ID foi preenchido
        if (string.IsNullOrEmpty(txID.Text))
        {
            await DisplayAlertAsync("Erro", "ID é obrigatório para consulta.", "OK");
            return;
        }

        // Consulta a pessoa no banco de dados SQLite pelo ID
        await _pessoaService.ConsultarID(txID.Text).ContinueWith(async t =>
        {
            // Se a consulta foi bem-sucedida e retornou resultados,
            if (t.IsCompletedSuccessfully && t.Result.Count > 0)
                // Obtém a primeira pessoa retornada pela consulta
                p = t.Result[0];
            else
            {
                // Se não houver resultados, exibe uma mensagem de erro
                await DisplayAlertAsync("Erro", "Pessoa não encontrada.", "OK");
                return;
            }
        });

        // Preenche os campos do formulário com os dados da pessoa consultada
        txNome.Text = p.Nome;
        txEmail.Text = p.Email;
    }

    private void btLimpar_Clicked(object sender, EventArgs e)
    {
        txID.Text = string.Empty;
        txNome.Text = string.Empty;
        txEmail.Text = string.Empty;
        lvListaPessoas.SelectedItem = null;
        txNome.Focus();
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        // Valida se os campos obrigatórios foram preenchidos
        if (string.IsNullOrEmpty(txNome.Text) || string.IsNullOrEmpty(txEmail.Text))
        {
            await DisplayAlertAsync("Erro", "Nome e Email são obrigatórios.", "OK");
            return;
        }

        // Cria uma nova instância de CPessoa com os dados do formulário
        CPessoa p = new CPessoa
        {
            Nome = txNome.Text,
            Email = txEmail.Text
        };

        // Insere a pessoa no banco de dados SQLite
        await _pessoaService.InsertPessoa(p).ContinueWith(async t =>
        {
            if (t.IsCompletedSuccessfully)
                await DisplayAlertAsync("Sucesso", "Pessoa incluída com sucesso.", "OK");
            else
                await DisplayAlertAsync("Erro", "Não foi possível incluir a pessoa.", "OK");
        });

        // Limpa os campos do formulário
        btLimpar_Clicked(sender, e);

        // Atualiza a lista de pessoas exibida na tela
        rvListaPessoas.IsRefreshing = true;
    }

    private async void btAlterar_Clicked(object sender, EventArgs e)
    {
        // Valida se os campos obrigatórios foram preenchidos
        if (string.IsNullOrEmpty(txID.Text))
        {
            await DisplayAlertAsync("Erro", "ID é obrigatório para alteração.", "OK");
            return;
        }

        // Cria uma nova instância de CPessoa com os dados do formulário
        CPessoa p = new CPessoa
        {
            Id = Convert.ToInt32(txID.Text),
            Nome = txNome.Text,
            Email = txEmail.Text
        };

        // Insere a pessoa no banco de dados SQLite
        await _pessoaService.UpdatePessoa(p).ContinueWith(async t =>
        {
            if (t.IsCompletedSuccessfully)
                await DisplayAlertAsync("Sucesso", "Pessoa alterada com sucesso.", "OK");
            else
                await DisplayAlertAsync("Erro", "Não foi possível alterar a pessoa.", "OK");
        });

        // Limpa os campos do formulário
        btLimpar_Clicked(sender, e);

        // Atualiza a lista de pessoas exibida na tela
        rvListaPessoas.IsRefreshing = true;
    }

    private async void btExcluir_Clicked(object sender, EventArgs e)
    {
        // Valida se os campos obrigatórios foram preenchidos
        if (string.IsNullOrEmpty(txID.Text))
        {
            await DisplayAlertAsync("Erro", "ID é obrigatório para deletar.", "OK");
            return;
        }

        // Cria uma nova instância de CPessoa com os dados do formulário
        CPessoa p = new CPessoa
        {
            Id = Convert.ToInt32(txID.Text),
        };

        // Exclui a pessoa do banco de dados SQLite
        await _pessoaService.DeletePessoa(p).ContinueWith(async t =>
        {
            if (t.IsCompletedSuccessfully)
                await DisplayAlertAsync("Sucesso", "Pessoa excluída com sucesso.", "OK");
            else
                await DisplayAlertAsync("Erro", "Não foi possível excluir a pessoa.", "OK");
        });

        // Limpa os campos do formulário
        btLimpar_Clicked(sender, e);

        // Atualiza a lista de pessoas exibida na tela
        rvListaPessoas.IsRefreshing = true;
    }

    private void pkOrdem_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Obtém o Picker que disparou o evento
        var picker = (Picker)sender;

        // Ordena a lista de pessoas com base na opção selecionada no Picker
        if (picker.SelectedIndex == 0)
            _pessoaService.OdernarPorNome(true); // Ordena por nome crescente
        else if (picker.SelectedIndex == 1)
            _pessoaService.OdernarPorNome(false); // Ordena por nome decrescente

        // Atualiza a lista de pessoas exibida na tela com a lista ordenada
        lvListaPessoas.ItemsSource = _pessoaService.PessoasFiltradas;
    }

    private async void sbBuscaPessoa_TextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            // Obtém o texto digitado no SearchBar
            rvListaPessoas.IsRefreshing = false;

            string a = e.OldTextValue; 
            string b = e.NewTextValue;

            // Limpa a lista de pessoas exibida na tela antes
            // de realizar a consulta
            _ListaPessoas.Clear();

            // Consulta as pessoas no banco de dados SQLite com base
            // no texto digitado
            List<CPessoa> aux = await _pessoaService.ConsultarNome(b);

            // Atualiza a lista de pessoas exibida na tela com os resultados
            // da consulta
            aux.ForEach(i => _ListaPessoas.Add(i));

            // Atualiza a lista de pessoas exibida na tela com a lista filtrada
            lvListaPessoas.ItemsSource = _ListaPessoas;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }

        // Desativa o indicador de atualização do CollectionView
        rvListaPessoas.IsRefreshing = false; 
    }

    private async void rvListaPessoas_Refreshing(object sender, EventArgs e)
    {
        try
        {
            // Atualiza a lista de pessoas exibida na tela
            _ListaPessoas.Clear();
            List<CPessoa> aux = await _pessoaService.GetPessoas();
            aux.ForEach(i => _ListaPessoas.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }

        // Desativa o indicador de atualização do CollectionView
        rvListaPessoas.IsRefreshing = false;
    }

    private void lvListaPessoas_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Obtém a pessoa selecionada no CollectionView
        var p = e.CurrentSelection.FirstOrDefault() as CPessoa;

        // Se houver uma pessoa selecionada,
        // preenche os campos do formulário com os dados da pessoa
        if (p != null)
        {
            txID.Text = p.Id.ToString();
            txNome.Text = p.Nome;
            txEmail.Text = p.Email;
            txNome.Focus();
        }

        // Limpa a seleção do CollectionView para permitir que o
        // usuário selecione o mesmo item novamente
        //((CollectionView)sender).SelectedItem = null;
    }
}