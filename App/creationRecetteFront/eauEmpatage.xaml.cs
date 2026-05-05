namespace MonApp;

using System.Globalization;

public partial class EauEmpatagePage : ContentPage
{
    public EauEmpatagePage()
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
        if (string.IsNullOrWhiteSpace(ratioEauParKgEntry.Text)
            || string.IsNullOrWhiteSpace(temperatureEauEmpatageEntry.Text))
        {
            await DisplayAlertAsync("Champ vide", "Le ratio et la temperature d'empatage sont obligatoires.", "OK");
            return;
        }

        if (!float.TryParse(ratioEauParKgEntry.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float ratioEauParKg)
            && !float.TryParse(ratioEauParKgEntry.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out ratioEauParKg))
        {
            await DisplayAlertAsync("Erreur de type", "Le ratio eau par kg doit etre un nombre valide.", "OK");
            return;
        }

        if (ratioEauParKg <= 0)
        {
            await DisplayAlertAsync("Erreur de valeur", "Le ratio eau par kg doit etre strictement positif.", "OK");
            return;
        }

        if (!int.TryParse(temperatureEauEmpatageEntry.Text, out int temperatureEauEmpatage))
        {
            await DisplayAlertAsync("Erreur de type", "La temperature d'empatage doit etre un entier valide.", "OK");
            return;
        }

        if (temperatureEauEmpatage <= 0)
        {
            await DisplayAlertAsync("Erreur de valeur", "La temperature d'empatage doit etre strictement positive.", "OK");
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
            int poidsTotalGrainsGrammes = App.RecetteEnCours.grains.Values.Sum();
            if (poidsTotalGrainsGrammes <= 0)
            {
                await DisplayAlertAsync("Erreur", "Ajoute au moins un grain avant cette etape.", "OK");
                await Navigation.PopAsync();
                return;
            }

            float poidsTotalGrainsKg = poidsTotalGrainsGrammes / 1000f;
            float eauEmpatage = MathF.Round(ratioEauParKg * poidsTotalGrainsKg, 2);

            App.RecetteEnCours.ratioEauParKg = ratioEauParKg;
            App.RecetteEnCours.eauEmpatage = eauEmpatage;
            App.RecetteEnCours.temperatureEauEmpatage = temperatureEauEmpatage;
        }
        catch (Exception)
        {
            App.AnnulerRecetteEnCours();
            await DisplayAlertAsync("Erreur", "Une erreur est survenue. La recette en cours a ete supprimee.", "OK");
            await Navigation.PopToRootAsync();
            return;
        }

        await Navigation.PushAsync(new AdditifsPage());
    }
}
