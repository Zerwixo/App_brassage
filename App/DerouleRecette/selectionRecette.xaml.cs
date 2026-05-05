namespace MonApp;

public partial class SelectionRecettePage : ContentPage
{
    public SelectionRecettePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (App.ListeRecetteGlobale.recettes.Count == 0)
        {
            await DisplayAlertAsync("Liste vide", "Aucune recette enregistree.", "OK");
            await Navigation.PopAsync();
            return;
        }

        recettePicker.ItemsSource = App.ListeRecetteGlobale.recettes
            .Select(r => string.IsNullOrWhiteSpace(r.nomRecette) ? "Recette sans nom" : r.nomRecette)
            .ToList();
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (recettePicker.SelectedIndex < 0)
        {
            await DisplayAlertAsync("Selection requise", "Choisis une recette avant de continuer.", "OK");
            return;
        }

        if (!App.SelectionnerRecetteParIndex(recettePicker.SelectedIndex))
        {
            await DisplayAlertAsync("Erreur", "Impossible de charger la recette selectionnee.", "OK");
            return;
        }

        await Navigation.PushAsync(new PeserGrainsRecettePage());
    }
}
