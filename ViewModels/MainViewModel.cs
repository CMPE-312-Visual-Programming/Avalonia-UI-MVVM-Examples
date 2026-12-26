using Avalonia_UI_MVVM_Examples.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia_UI_MVVM_Examples.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public NumberListGenerator NumberListGenerator { get; } = new NumberListGenerator();
    
    [ObservableProperty]
    private bool _isButtonVisible = false;

    [RelayCommand]
    private void GenerateNumbers()
    {
        NumberListGenerator.GenerateNumbers();
        IsButtonVisible = true;

    }

    [RelayCommand]
    private void IncreaseSort()
    {
        NumberListGenerator.SortNumbers(true);
    }

    [RelayCommand]
    private void DecreaseSort()
    {
        NumberListGenerator.SortNumbers(false);
    }
}