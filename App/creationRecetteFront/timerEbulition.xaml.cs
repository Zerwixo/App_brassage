namespace MonApp;

public partial class TimerEbulitionPage : ContentPage
{
    public TimerEbulitionPage()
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
        if (string.IsNullOrWhiteSpace(timerEbulitionEntry.Text))
        {
            await DisplayAlertAsync("Champ vide", "Le champ timer ebulition est obligatoire.", "OK");
            return;
        }

        if (!int.TryParse(timerEbulitionEntry.Text, out int timerEbulition) || timerEbulition <= 0)
        {
            await DisplayAlertAsync("Erreur de type", "Le timer ebulition doit etre un entier positif.", "OK");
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
            App.RecetteEnCours.timerEbulition = timerEbulition;
            App.FinaliserRecetteEnCours();
            Data.SauvegardeData(App.ListeRecetteGlobale);
        }
        catch (Exception)
        {
            App.AnnulerRecetteEnCours();
            await DisplayAlertAsync("Erreur", "Une erreur est survenue. La recette en cours a ete supprimee.", "OK");
            await Navigation.PopToRootAsync();
            return;
        }

        await DisplayAlertAsync("Succes", "Recette creee avec succes.", "OK");
        await Navigation.PopToRootAsync();
    }
}
