namespace MonApp;
public class ListeRecette
{
    public List<Recettes> recettes;
    public List<Ingredient> grains;
    public List<Ingredient> additifs;
    public List<Ingredient> houblons;

    public ListeRecette()
    {
        recettes = new List<Recettes>();
        grains = new List<Ingredient>();
        additifs = new List<Ingredient>();
        houblons = new List<Ingredient>();
    }
}