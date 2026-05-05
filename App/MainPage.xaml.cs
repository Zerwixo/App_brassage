namespace MonApp;

public partial class MainPage : ContentPage
{

	public MainPage()
	{
		InitializeComponent();
	}

	private async void GoToCreationRecette(object? sender, EventArgs e)
	{
		App.DemarrerNouvelleRecette();
		await Navigation.PushAsync(new NomRecettePage());
	}

	private async void GoToAjoutIngredient(object? sender, EventArgs e)
	{
		await Navigation.PushAsync(new AjoutIngredient());
	}

	private async void GoToDerouleRecette(object? sender, EventArgs e)
	{
		await Navigation.PushAsync(new SelectionRecettePage());
	}
}
