using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia_UI_MVVM_Examples.Models;

public partial class Chronometer:ObservableObject
{
    [ObservableProperty]
    private string _timerValue;

    private DispatcherTimer _timer;
    private TimeSpan _elapsedTime = TimeSpan.Zero;
    
    public bool IsTimerRunning{get; private set;}

    public Chronometer()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        TimerValue = _elapsedTime.ToString(@"hh\:mm\:ss");
        _timer.Tick += Timer_Tick;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _elapsedTime = _elapsedTime.Add(TimeSpan.FromSeconds(1));

        TimerValue = _elapsedTime.ToString(@"hh\:mm\:ss");
    }

    public void IncreaseTimer()
    {
        if (_timer.IsEnabled)
        {
            _timer.Stop();
            IsTimerRunning = false;
        }
        else
        {
            _timer.Start();
            IsTimerRunning = true;
        }
    }

    public void ResetTimer()
    {
        _timer.Stop();
        _elapsedTime = TimeSpan.Zero;
        TimerValue = _elapsedTime.ToString(@"hh\:mm\:ss");
        IsTimerRunning = false;
    }
    
}