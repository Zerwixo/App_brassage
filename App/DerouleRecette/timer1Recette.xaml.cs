namespace MonApp;

public partial class Timer1RecettePage : ContentPage
{
    private IDispatcherTimer? _timer;
    private TimeSpan _tempsRestant;
    private bool _isRunning;
    private bool _isFinished;

    public Timer1RecettePage()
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

        int minutes = App.RecetteSelectionnee.timer1;
        if (minutes <= 0)
        {
            await DisplayAlertAsync("Erreur", "Le timer1 de cette recette est invalide.", "OK");
            await Navigation.PopAsync();
            return;
        }

        titreLabel.Text = $"Timer 1 ({minutes} min)";
        _tempsRestant = TimeSpan.FromMinutes(minutes);
        _isRunning = false;
        _isFinished = false;
        startPauseButton.IsEnabled = true;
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
        if (_tempsRestant <= TimeSpan.Zero)
        {
            _tempsRestant = TimeSpan.Zero;
            AfficherTemps();
            FinTimer();
            return;
        }

        AfficherTemps();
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
            await TextToSpeech.Default.SpeakAsync("Timer terminé");
        }
        catch
        {
        }

        await DisplayAlertAsync("Sonnerie", "Timer 1 termine.", "OK");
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

        await Navigation.PushAsync(new ChaufferMoshOutRecettePage());
    }
}
