namespace MonApp;

public class Ingredient
{
    public string Nom { get; set; } = string.Empty;
    public double RendementPercent { get; set; }
    public double CouleurEbc { get; set; }
    public string Type { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{Nom} - {RendementPercent:0.##}% - {CouleurEbc:0.##} EBC";
    }
}
