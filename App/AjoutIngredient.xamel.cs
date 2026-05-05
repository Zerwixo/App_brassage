namespace MonApp;

using System.Globalization;

public partial class AjoutIngredient : ContentPage
{

	public AjoutIngredient()
	{
		InitializeComponent();
		typePicker.ItemsSource = new List<string> { "grain", "additif", "houblon" };
	}

	private async void retour_Clicked(object? sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

	private async void valider_Clicked(object? sender, EventArgs e)
    {
		string nom = nomIngredientEntry.Text?.Trim() ?? string.Empty;
		string rendementTexte = rendementEntry.Text?.Trim() ?? string.Empty;
		string couleurTexte = couleurEntry.Text?.Trim() ?? string.Empty;
		string? type = typePicker.SelectedItem as string;

		if (string.IsNullOrWhiteSpace(nom)
			|| string.IsNullOrWhiteSpace(rendementTexte)
			|| string.IsNullOrWhiteSpace(couleurTexte)
			|| string.IsNullOrWhiteSpace(type))
		{
			await DisplayAlertAsync("Champs vides", "Remplis tous les champs avant de valider.", "OK");
			return;
		}

		if (!double.TryParse(rendementTexte, NumberStyles.Float, CultureInfo.InvariantCulture, out double rendement)
			&& !double.TryParse(rendementTexte, NumberStyles.Float, CultureInfo.CurrentCulture, out rendement))
		{
			await DisplayAlertAsync("Erreur de type", "Le rendement doit etre un nombre valide.", "OK");
			return;
		}

		if (!double.TryParse(couleurTexte, NumberStyles.Float, CultureInfo.InvariantCulture, out double couleurEbc)
			&& !double.TryParse(couleurTexte, NumberStyles.Float, CultureInfo.CurrentCulture, out couleurEbc))
		{
			await DisplayAlertAsync("Erreur de type", "La couleur EBC doit etre un nombre valide.", "OK");
			return;
		}

		var ingredient = new Ingredient
		{
			Nom = nom,
			RendementPercent = rendement,
			CouleurEbc = couleurEbc,
			Type = type
		};

		switch (type)
		{
			case "grain":
				App.ListeRecetteGlobale.grains.Add(ingredient);
				break;
			case "additif":
				App.ListeRecetteGlobale.additifs.Add(ingredient);
				break;
			case "houblon":
				App.ListeRecetteGlobale.houblons.Add(ingredient);
				break;
		}

		Data.SauvegardeData(App.ListeRecetteGlobale);

		await DisplayAlertAsync("Validation", "Ingredient enregistre. Retour a la page precedente.", "OK");
		await Navigation.PopAsync();
        
    }
}