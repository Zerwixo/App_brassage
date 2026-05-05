namespace MonApp;

using System.Globalization;

public partial class VolumeFinalPage : ContentPage
{
    public VolumeFinalPage()
    {
        InitializeComponent();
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
        if (string.IsNullOrWhiteSpace(volumeFinalEntry.Text))
        {
            await DisplayAlertAsync("Champ vide", "Le volume final est obligatoire.", "OK");
            return;
        }

        if (!float.TryParse(volumeFinalEntry.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float volumeFinal)
            && !float.TryParse(volumeFinalEntry.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out volumeFinal))
        {
            await DisplayAlertAsync("Erreur de type", "Le volume final doit etre un nombre valide.", "OK");
            return;
        }

        if (volumeFinal <= 0)
        {
            await DisplayAlertAsync("Erreur de valeur", "Le volume final doit etre strictement positif.", "OK");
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
            App.RecetteEnCours.VolumeFinal = volumeFinal;
        }
        catch (Exception)
        {
            App.AnnulerRecetteEnCours();
            await DisplayAlertAsync("Erreur", "Une erreur est survenue. La recette en cours a ete supprimee.", "OK");
            await Navigation.PopToRootAsync();
            return;
        }

        await Navigation.PushAsync(new GrainPage());
    }
}
