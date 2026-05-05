namespace MonApp;

public partial class NomRecettePage : ContentPage
{
    public NomRecettePage()
    {
        InitializeComponent();
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        App.AnnulerRecetteEnCours();
        await Navigation.PopAsync();
    }

    private async void Menu_Clicked(object? sender, EventArgs e)
    {
        App.AnnulerRecetteEnCours();
        await Navigation.PopToRootAsync();
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nomRecetteEntry.Text))
        {
            await DisplayAlertAsync("Champ vide", "Le nom de la recette est obligatoire.", "OK");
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
            App.RecetteEnCours.nomRecette = nomRecetteEntry.Text.Trim();
        }
        catch (Exception)
        {
            App.AnnulerRecetteEnCours();
            await DisplayAlertAsync("Erreur", "Une erreur est survenue. La recette en cours a ete supprimee.", "OK");
            await Navigation.PopToRootAsync();
            return;
        }

        await Navigation.PushAsync(new VolumeFinalPage());
    }
}
