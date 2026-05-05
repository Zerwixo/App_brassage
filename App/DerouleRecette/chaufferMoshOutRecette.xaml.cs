namespace MonApp;

public partial class ChaufferMoshOutRecettePage : ContentPage
{
    public ChaufferMoshOutRecettePage()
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

        temperatureMoshOutLabel.Text = $"Temperature cible: {App.RecetteSelectionnee.temperatureMoshOut} C";
        chauffeLanceeCheck.IsChecked = false;
        temperatureAtteinteCheck.IsChecked = false;
        suivantButton.IsEnabled = false;
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void MoshOutCheck_Changed(object? sender, CheckedChangedEventArgs e)
    {
        suivantButton.IsEnabled = chauffeLanceeCheck.IsChecked && temperatureAtteinteCheck.IsChecked;
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (!chauffeLanceeCheck.IsChecked || !temperatureAtteinteCheck.IsChecked)
        {
            await DisplayAlertAsync("Verification", "Coche les deux cases avant de continuer.", "OK");
            return;
        }

        await Navigation.PushAsync(new Timer2RecettePage());
    }
}
