namespace MonApp;

using System.Collections.ObjectModel;

public partial class EbulitionHoublonsRecettePage : ContentPage
{
    public ObservableCollection<GrainCheckItem> HoublonItems { get; } = new();

    public EbulitionHoublonsRecettePage()
    {
        InitializeComponent();
        BindingContext = this;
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

        var recette = App.RecetteSelectionnee;

        nomRecetteLabel.Text = $"Recette: {recette.nomRecette}";
        ebulitionCheck.IsChecked = false;
        HoublonItems.Clear();

        foreach (var houblon in recette.houblons)
        {
            HoublonItems.Add(new GrainCheckItem
            {
                DisplayText = $"{houblon.Key}: {houblon.Value} g",
                IsChecked = false
            });
        }

        if (HoublonItems.Count == 0)
        {
            await DisplayAlertAsync("Aucun houblon", "Cette recette n'a pas de houblons a peser.", "OK");
        }

        UpdateSuivantState();
    }

    private void UpdateSuivantState()
    {
        suivantButton.IsEnabled = ebulitionCheck.IsChecked
                                  && HoublonItems.Count > 0
                                  && HoublonItems.All(h => h.IsChecked);
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void Checks_Changed(object? sender, CheckedChangedEventArgs e)
    {
        UpdateSuivantState();
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (!suivantButton.IsEnabled)
        {
            await DisplayAlertAsync("Verification", "Fais l'ebullition et coche tous les houblons avant de continuer.", "OK");
            return;
        }

        await Navigation.PushAsync(new TimerEbulitionRecettePage());
    }
}
