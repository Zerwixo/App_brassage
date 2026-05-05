namespace MonApp;

public partial class MilieuPage : ContentPage
{
    public MilieuPage()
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
        if (string.IsNullOrWhiteSpace(timer1Entry.Text)
            || string.IsNullOrWhiteSpace(temperatureMoshOutEntry.Text)
            || string.IsNullOrWhiteSpace(timer2Entry.Text)
            || string.IsNullOrWhiteSpace(rincage1Entry.Text)
            || string.IsNullOrWhiteSpace(timer3Entry.Text)
            || string.IsNullOrWhiteSpace(rincage2Entry.Text)
            || string.IsNullOrWhiteSpace(timer4Entry.Text)
            || string.IsNullOrWhiteSpace(rincage3Entry.Text))
        {
            await DisplayAlertAsync("Champ vide", "Tous les champs du milieu sont obligatoires.", "OK");
            return;
        }

        if (!int.TryParse(timer1Entry.Text, out int timer1)
            || !int.TryParse(temperatureMoshOutEntry.Text, out int temperatureMoshOut)
            || !int.TryParse(timer2Entry.Text, out int timer2)
            || !int.TryParse(rincage1Entry.Text, out int rincage1)
            || !int.TryParse(timer3Entry.Text, out int timer3)
            || !int.TryParse(rincage2Entry.Text, out int rincage2)
            || !int.TryParse(timer4Entry.Text, out int timer4)
            || !int.TryParse(rincage3Entry.Text, out int rincage3))
        {
            await DisplayAlertAsync("Erreur de type", "Tous les champs du milieu doivent etre des entiers.", "OK");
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
            App.RecetteEnCours.timer1 = timer1;
            App.RecetteEnCours.temperatureMoshOut = temperatureMoshOut;
            App.RecetteEnCours.timer2 = timer2;
            App.RecetteEnCours.rincage1 = rincage1;
            App.RecetteEnCours.timer3 = timer3;
            App.RecetteEnCours.rincage2 = rincage2;
            App.RecetteEnCours.timer4 = timer4;
            App.RecetteEnCours.rincage3 = rincage3;
        }
        catch (Exception)
        {
            App.AnnulerRecetteEnCours();
            await DisplayAlertAsync("Erreur", "Une erreur est survenue. La recette en cours a ete supprimee.", "OK");
            await Navigation.PopToRootAsync();
            return;
        }

        await Navigation.PushAsync(new HoublonsPage());
    }
}
