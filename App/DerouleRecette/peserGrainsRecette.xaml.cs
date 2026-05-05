namespace MonApp;

using System.Collections.ObjectModel;

public class GrainCheckItem
{
    public string DisplayText { get; set; } = string.Empty;
    public bool IsChecked { get; set; }
}

public partial class PeserGrainsRecettePage : ContentPage
{
    public ObservableCollection<GrainCheckItem> GrainItems { get; } = new();

    public PeserGrainsRecettePage()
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
        GrainItems.Clear();

        foreach (var grain in recette.grains)
        {
            GrainItems.Add(new GrainCheckItem
            {
                DisplayText = $"{grain.Key}: {grain.Value} g",
                IsChecked = false
            });
        }

        suivantButton.IsEnabled = GrainItems.Count > 0 && GrainItems.All(g => g.IsChecked);

        if (GrainItems.Count == 0)
        {
            await DisplayAlertAsync("Aucun grain", "Cette recette n'a pas de grains a peser.", "OK");
        }
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void GrainCheck_Changed(object? sender, CheckedChangedEventArgs e)
    {
        suivantButton.IsEnabled = GrainItems.Count > 0 && GrainItems.All(g => g.IsChecked);
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (!GrainItems.All(g => g.IsChecked))
        {
            await DisplayAlertAsync("Verification", "Coche toutes les cases avant de continuer.", "OK");
            return;
        }

        await Navigation.PushAsync(new PeserEauEmpatageRecettePage());
    }
}
