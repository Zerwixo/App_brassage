
public class Recettes
{
    public Dictionary<GrainType, int> grains;
    public int eauEmpetage;
    public Dictionary<AdditifType, int> additifs;
    // a mettre tout de suite dans l'eau
    public int temperatureEauEmpetage;
    // on chauffe l'eau (possible a distance)
    // si eau chaude : empetage (mettre grains)
    public int levure;
    public int timer1;
    public int PH;
    // apres 30 mins alarme tester le PH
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
    public Dictionary<HoublonType, int> houblons;
    public int timerEmulition;
    // on met le 1er au debut, le deuxieme 15 min de la fin et 3eme a la fin
    // mise en fermetteur + levure
}
