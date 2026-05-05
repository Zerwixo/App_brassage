namespace MonApp;

public partial class AdditifsPage : ContentPage
{
    public AdditifsPage()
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

        
        if (App.ListeRecetteGlobale.additifs.Count == 0)
        {
            await DisplayAlertAsync("Liste vide", "La liste des additifs est vide.", "OK");
            App.AnnulerRecetteEnCours();
            await Navigation.PopToRootAsync();
            return;
        }
        
        additifPicker.ItemsSource = App.ListeRecetteGlobale.additifs;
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

        /*
        if (App.RecetteEnCours.additifs.Count == 0)
        {
            await DisplayAlertAsync("Aucun additif", "Ajoute au moins un additif avec le bouton Enregistrer.", "OK");
            return;
        }
        */
        await Navigation.PushAsync(new MilieuPage());
    }

    private async void Enregistrer_Clicked(object? sender, EventArgs e)
    {
        if (additifPicker.SelectedItem is null)
        {
            await DisplayAlertAsync("Selection requise", "Choisis un additif avant d'enregistrer.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(quantiteAdditifEntry.Text))
        {
            await DisplayAlertAsync("Champ vide", "Saisis une quantite pour l'additif.", "OK");
            return;
        }

        if (!int.TryParse(quantiteAdditifEntry.Text, out int quantiteAdditif) || quantiteAdditif <= 0)
        {
            await DisplayAlertAsync("Erreur de type", "La quantite de l'additif doit etre un entier positif.", "OK");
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
            var ingredient = (Ingredient)additifPicker.SelectedItem!;
            App.RecetteEnCours.additifs[ingredient.Nom] = quantiteAdditif;
            additifPicker.SelectedItem = null;
            quantiteAdditifEntry.Text = string.Empty;
            await DisplayAlertAsync("Enregistre", "Additif ajoute a la recette.", "OK");
        }
        catch (Exception)
        {
            App.AnnulerRecetteEnCours();
            await DisplayAlertAsync("Erreur", "Une erreur est survenue. La recette en cours a ete supprimee.", "OK");
            await Navigation.PopToRootAsync();
        }
    }
}
