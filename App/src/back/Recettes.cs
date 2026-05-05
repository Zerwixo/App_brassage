namespace MonApp;

public class Recettes
{
    public string nomRecette;
    public float volumeFinal;
    public float VolumeFinal
    {
        get => volumeFinal;
        set => volumeFinal = value;
    }
    public Dictionary<string, int> grains;
    public float ratioEauParKg;
    public float eauEmpatage;
    public Dictionary<string, int> additifs;
    // a mettre tout de suite dans l'eau
    public int temperatureEauEmpatage;
    // on chauffe l'eau (possible a distance)
    // si eau chaude : empatage (mettre grains)
    public int timer1;

    // alarme a la fin du timer
    public int temperatureMoshOut;
    // lancer le chauffe eau au mosh out
    // alarme quand température atteinte
    public int timer2;
    // alarme a la fin du timer
    // soutrage recette
    public int rincage1;
    public int timer3;
    public int rincage2;
    public int timer4;
    public int rincage3;

    // chauffer a ebulition
    // alarme quand ebulition atteinte
    public Dictionary<string, int> houblons;
    public int timerEbulition;
    // on met le 1er au debut, le deuxieme 15 min de la fin et 3eme a la fin
    // mise en fermenteur

    public Recettes()
    {
        nomRecette = string.Empty;
        grains = new Dictionary<string, int>();
        additifs = new Dictionary<string, int>();
        houblons = new Dictionary<string, int>();
    }
}
