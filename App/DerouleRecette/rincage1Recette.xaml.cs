namespace MonApp;

public partial class Rincage1RecettePage : ContentPage
{
    public Rincage1RecettePage()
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

        rincageLabel.Text = $"Quantite de rincage: {App.RecetteSelectionnee.rincage1}";
        rincageCheck.IsChecked = false;
        suivantButton.IsEnabled = false;
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void RincageCheck_Changed(object? sender, CheckedChangedEventArgs e)
    {
        suivantButton.IsEnabled = rincageCheck.IsChecked;
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (!rincageCheck.IsChecked)
        {
            await DisplayAlertAsync("Verification", "Coche la case avant de continuer.", "OK");
            return;
        }

        await Navigation.PushAsync(new Timer3RecettePage());
    }
}
