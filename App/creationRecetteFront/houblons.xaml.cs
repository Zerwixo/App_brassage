namespace MonApp;

public partial class HoublonsPage : ContentPage
{
    public HoublonsPage()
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

        if (App.ListeRecetteGlobale.houblons.Count == 0)
        {
            await DisplayAlertAsync("Liste vide", "La liste des houblons est vide.", "OK");
            App.AnnulerRecetteEnCours();
            await Navigation.PopToRootAsync();
            return;
        }

        houblonPicker.ItemsSource = App.ListeRecetteGlobale.houblons;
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

        if (App.RecetteEnCours.houblons.Count == 0)
        {
            await DisplayAlertAsync("Aucun houblon", "Ajoute au moins un houblon avec le bouton Enregistrer.", "OK");
            return;
        }

        await Navigation.PushAsync(new TimerEbulitionPage());
    }

    private async void Enregistrer_Clicked(object? sender, EventArgs e)
    {
        if (houblonPicker.SelectedItem is null)
        {
            await DisplayAlertAsync("Selection requise", "Choisis un houblon avant d'enregistrer.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(quantiteHoublonEntry.Text))
        {
            await DisplayAlertAsync("Champ vide", "Saisis une quantite pour le houblon.", "OK");
            return;
        }

        if (!int.TryParse(quantiteHoublonEntry.Text, out int quantiteHoublon) || quantiteHoublon <= 0)
        {
            await DisplayAlertAsync("Erreur de type", "La quantite du houblon doit etre un entier positif.", "OK");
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
            var ingredient = (Ingredient)houblonPicker.SelectedItem!;
            App.RecetteEnCours.houblons[ingredient.Nom] = quantiteHoublon;
            houblonPicker.SelectedItem = null;
            quantiteHoublonEntry.Text = string.Empty;
            await DisplayAlertAsync("Enregistre", "Houblon ajoute a la recette.", "OK");
        }
        catch (Exception)
        {
            App.AnnulerRecetteEnCours();
            await DisplayAlertAsync("Erreur", "Une erreur est survenue. La recette en cours a ete supprimee.", "OK");
            await Navigation.PopToRootAsync();
        }
    }
}
