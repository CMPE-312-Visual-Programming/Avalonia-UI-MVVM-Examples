using Avalonia_UI_MVVM_Examples.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia_UI_MVVM_Examples.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _buttonContent;
    public Chronometer Chronometer { get; } = new Chronometer();

    public MainViewModel()
    {
        ButtonContent = "Start";
    }
    
    [RelayCommand]
    private void StartTimer()
    {
        Chronometer.IncreaseTimer();
        ButtonContent = Chronometer.IsTimerRunning?"Stop" : "Start";
    }

    [RelayCommand]
    private void ResetTimer()
    {
        Chronometer.ResetTimer();
        ButtonContent = Chronometer.IsTimerRunning?"Stop" : "Start";
    }
    
}