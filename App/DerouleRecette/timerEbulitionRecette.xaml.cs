namespace MonApp;

public partial class TimerEbulitionRecettePage : ContentPage
{
    private IDispatcherTimer? _timer;
    private TimeSpan _tempsRestant;
    private bool _isRunning;
    private bool _isFinished;
    private bool _secondAlarmDone;
    private List<KeyValuePair<string, int>> _houblons = new();

    public TimerEbulitionRecettePage()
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

        var recette = App.RecetteSelectionnee;

        if (recette.timerEbulition <= 0)
        {
            await DisplayAlertAsync("Erreur", "Le timer d'ebulition est invalide.", "OK");
            await Navigation.PopAsync();
            return;
        }

        _houblons = recette.houblons.ToList();
        if (_houblons.Count == 0)
        {
            await DisplayAlertAsync("Erreur", "Aucun houblon defini pour cette recette.", "OK");
            await Navigation.PopAsync();
            return;
        }

        _tempsRestant = TimeSpan.FromMinutes(recette.timerEbulition);
        _isRunning = false;
        _isFinished = false;
        _secondAlarmDone = false;

        titreLabel.Text = $"Timer ebulition ({recette.timerEbulition} min)";
        consignePremierLabel.Text = $"Ajouter le 1er houblon: {_houblons[0].Key} ({_houblons[0].Value} g), puis cocher.";

        if (_houblons.Count >= 2)
        {
            consigneDeuxiemeLabel.Text = $"2e houblon: {_houblons[1].Key} ({_houblons[1].Value} g) -> alarme a 15 min de la fin.";
        }
        else
        {
            consigneDeuxiemeLabel.Text = "Pas de 2e houblon configure.";
        }

        if (_houblons.Count >= 3)
        {
            consigneTroisiemeLabel.Text = $"3e houblon: {_houblons[2].Key} ({_houblons[2].Value} g) -> a la fin du timer.";
        }
        else
        {
            consigneTroisiemeLabel.Text = "Pas de 3e houblon configure.";
        }

        premierHoublonCheck.IsChecked = false;
        startPauseButton.IsEnabled = false;
        startPauseButton.Text = "Lancer";
        suivantButton.IsEnabled = false;
        AfficherTemps();
    }

    private void EnsureTimer()
    {
        if (_timer is not null)
        {
            return;
        }

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (_tempsRestant <= TimeSpan.Zero)
        {
            return;
        }

        _tempsRestant -= TimeSpan.FromSeconds(1);

        if (!_secondAlarmDone && _houblons.Count >= 2 && _tempsRestant <= TimeSpan.FromMinutes(15))
        {
            _secondAlarmDone = true;
            _ = SignalerDeuxiemeHoublonAsync();
        }

        if (_tempsRestant <= TimeSpan.Zero)
        {
            _tempsRestant = TimeSpan.Zero;
            AfficherTemps();
            FinTimer();
            return;
        }

        AfficherTemps();
    }

    private async Task SignalerDeuxiemeHoublonAsync()
    {
        try
        {
            Vibration.Default.Vibrate(TimeSpan.FromSeconds(1));
        }
        catch
        {
        }

        try
        {
            await TextToSpeech.Default.SpeakAsync("Ajoute le deuxième houblon");
        }
        catch
        {
        }

        await DisplayAlertAsync(
            "Alerte houblon",
            $"Il reste 15 minutes. Ajoute le 2e houblon: {_houblons[1].Key} ({_houblons[1].Value} g).",
            "OK");
    }

    private async void FinTimer()
    {
        if (_timer is not null)
        {
            _timer.Stop();
        }

        _isRunning = false;
        _isFinished = true;
        startPauseButton.IsEnabled = false;
        startPauseButton.Text = "Termine";
        suivantButton.IsEnabled = true;

        try
        {
            Vibration.Default.Vibrate(TimeSpan.FromSeconds(1));
        }
        catch
        {
        }

        try
        {
            await TextToSpeech.Default.SpeakAsync("Timer ébullition terminé");
        }
        catch
        {
        }

        if (_houblons.Count >= 3)
        {
            await DisplayAlertAsync(
                "Fin du timer",
                $"Ajoute maintenant le 3e houblon: {_houblons[2].Key} ({_houblons[2].Value} g).",
                "OK");
            return;
        }

        await DisplayAlertAsync("Fin du timer", "Timer d'ebulition termine.", "OK");
    }

    private void AfficherTemps()
    {
        int totalSeconds = (int)Math.Ceiling(_tempsRestant.TotalSeconds);
        if (totalSeconds < 0)
        {
            totalSeconds = 0;
        }

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        tempsRestantLabel.Text = $"{minutes:00}:{seconds:00}";
    }

    private void PremierHoublonCheck_Changed(object? sender, CheckedChangedEventArgs e)
    {
        if (_isFinished)
        {
            return;
        }

        startPauseButton.IsEnabled = e.Value;
    }

    private async void Retour_Clicked(object? sender, EventArgs e)
    {
        if (_timer is not null && _isRunning)
        {
            _timer.Stop();
            _isRunning = false;
        }

        await Navigation.PopAsync();
    }

    private void StartPause_Clicked(object? sender, EventArgs e)
    {
        if (_isFinished)
        {
            return;
        }

        if (!premierHoublonCheck.IsChecked)
        {
            return;
        }

        EnsureTimer();

        if (_isRunning)
        {
            _timer!.Stop();
            _isRunning = false;
            startPauseButton.Text = "Reprendre";
            return;
        }

        _timer!.Start();
        _isRunning = true;
        startPauseButton.Text = "Pause";
    }

    private async void Suivant_Clicked(object? sender, EventArgs e)
    {
        if (!_isFinished)
        {
            await DisplayAlertAsync("Verification", "Tu peux continuer uniquement quand le timer est fini.", "OK");
            return;
        }

        await Navigation.PushAsync(new MiseEnFermenteurRecettePage());
    }
}
