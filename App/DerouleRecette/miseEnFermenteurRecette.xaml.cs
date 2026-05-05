namespace MonApp;

public partial class MiseEnFermenteurRecettePage : ContentPage
{
    public MiseEnFermenteurRecettePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (App.RecetteSelectionnee is null)
        {
            await DisplayAlertAsync("Erreur", "Aucune recette selectionnee.", "OK");
            await Navigation.PopAsync();
            return;
        }

        nomRecetteLabel.Text = $"Recette: {App.RecetteSelectionnee.nomRecette}";
        fermenteurCheck.IsChecked = false;
        validerButton.IsEnabled = false;
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void FermenteurCheck_Changed(object? sender, CheckedChangedEventArgs e)
    {
        validerButton.IsEnabled = fermenteurCheck.IsChecked;
    }

    private async void Valider_Clicked(object? sender, EventArgs e)
    {
        if (!fermenteurCheck.IsChecked)
        {
            await DisplayAlertAsync("Verification", "Coche la case avant de valider.", "OK");
            return;
        }

        await DisplayAlertAsync("Recette finie", "La recette est terminee.", "OK");
        await Navigation.PopToRootAsync();
    }
}
