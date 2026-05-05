namespace MonApp;

public partial class GrainPage : ContentPage
{
    public GrainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (App.RecetteEnCours is null)
        {
            await DisplayAlertAsync("Erreur", "Aucune recette en cours de creation.", "OK");
            await Navigation.PopToRootAsync();
            return;
        }

        if (App.ListeRecetteGlobale.grains.Count == 0)
        {
            await DisplayAlertAsync("Liste vide", "La liste des grains est vide.", "OK");
            App.AnnulerRecetteEnCours();
            await Navigation.PopToRootAsync();
            return;
        }

        grainPicker.ItemsSource = App.ListeRecetteGlobale.grains;
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void Menu_Clicked(object? sender, EventArgs e)
    {
        App.AnnulerRecetteEnCours();
        await Navigation.PopToRootAsync();
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (App.RecetteEnCours is null)
        {
            await DisplayAlertAsync("Erreur", "Aucune recette en cours de creation.", "OK");
            await Navigation.PopToRootAsync();
            return;
        }

        if (App.RecetteEnCours.grains.Count == 0)
        {
            await DisplayAlertAsync("Aucun grain", "Ajoute au moins un grain avec le bouton Enregistrer.", "OK");
            return;
        }

        await Navigation.PushAsync(new EauEmpatagePage());
    }

    private async void Enregistrer_Clicked(object? sender, EventArgs e)
    {
        if (grainPicker.SelectedItem is null)
        {
            await DisplayAlertAsync("Selection requise", "Choisis un grain avant d'enregistrer.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(quantiteGrainEntry.Text))
        {
            await DisplayAlertAsync("Champ vide", "Saisis une quantite pour le grain.", "OK");
            return;
        }

        if (!int.TryParse(quantiteGrainEntry.Text, out int quantiteGrain) || quantiteGrain <= 0)
        {
            await DisplayAlertAsync("Erreur de type", "La quantite du grain doit etre un entier positif.", "OK");
            return;
        }

        if (App.RecetteEnCours is null)
        {
            await DisplayAlertAsync("Erreur", "Aucune recette en cours de creation.", "OK");
            await Navigation.PopToRootAsync();
            return;
        }

        try
        {
            var ingredient = (Ingredient)grainPicker.SelectedItem!;
            App.RecetteEnCours.grains[ingredient.Nom] = quantiteGrain;
            grainPicker.SelectedItem = null;
            quantiteGrainEntry.Text = string.Empty;
            await DisplayAlertAsync("Enregistre", "Grain ajoute a la recette.", "OK");
        }
        catch (Exception)
        {
            App.AnnulerRecetteEnCours();
            await DisplayAlertAsync("Erreur", "Une erreur est survenue. La recette en cours a ete supprimee.", "OK");
            await Navigation.PopToRootAsync();
        }
    }
}
