namespace AppCopaHAS.Views.Jogadores;

using AppCopaHAS.ViewModels;

public partial class CadastroJogadorView : ContentPage
{
    CadastroJogadorViewModel viewModel;
    public CadastroJogadorView()
	{
		InitializeComponent();


        viewModel = new CadastroJogadorViewModel();
        BindingContext = viewModel;
        Title = "CadastroJogador";
    }
}