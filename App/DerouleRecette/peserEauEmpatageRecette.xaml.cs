namespace MonApp;

public partial class PeserEauEmpatageRecettePage : ContentPage
{
    public PeserEauEmpatageRecettePage()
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

        var recette = App.RecetteSelectionnee;
        nomRecetteLabel.Text = $"Recette: {recette.nomRecette}";
        eauEmpatageLabel.Text = $"Eau d'empatage a peser: {recette.eauEmpatage:0.##} L";
        temperatureEauEmpatageLabel.Text = $"2. Chauffer a la temperature: {recette.temperatureEauEmpatage} C";

        eauPeseeCheck.IsChecked = false;
        eauChauffeeCheck.IsChecked = false;
        grainAjouteCheck.IsChecked = false;
        suivantButton.IsEnabled = false;
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void EtapeCheck_Changed(object? sender, CheckedChangedEventArgs e)
    {
        suivantButton.IsEnabled = eauPeseeCheck.IsChecked
            && eauChauffeeCheck.IsChecked
            && grainAjouteCheck.IsChecked;
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (!eauPeseeCheck.IsChecked || !eauChauffeeCheck.IsChecked || !grainAjouteCheck.IsChecked)
        {
            await DisplayAlertAsync("Verification", "Coche toutes les cases avant de continuer.", "OK");
            return;
        }

        await Navigation.PushAsync(new Timer1RecettePage());
    }
}
