using Microsoft.Extensions.DependencyInjection;

namespace MonApp;

public partial class App : Application
{
	public static ListeRecette ListeRecetteGlobale { get; private set; } = null!;
	public static Recettes? RecetteEnCours { get; private set; }
	public static Recettes? RecetteSelectionnee { get; private set; }

	public App()
	{
		InitializeComponent();
		ListeRecetteGlobale = Data.RecuperationData();
		RecetteEnCours = null;
		RecetteSelectionnee = null;
	}

	public static void DemarrerNouvelleRecette()
	{
		var recette = new Recettes();
		ListeRecetteGlobale.recettes.Add(recette);
		RecetteEnCours = recette;
	}

	public static void AnnulerRecetteEnCours()
	{
		if (RecetteEnCours is null)
		{
			return;
		}

		ListeRecetteGlobale.recettes.Remove(RecetteEnCours);
		RecetteEnCours = null;
	}

	public static void FinaliserRecetteEnCours()
	{
		RecetteEnCours = null;
	}

	public static bool SelectionnerRecetteParIndex(int index)
	{
		if (index < 0 || index >= ListeRecetteGlobale.recettes.Count)
		{
			RecetteSelectionnee = null;
			return false;
		}

		RecetteSelectionnee = ListeRecetteGlobale.recettes[index];
		return true;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}