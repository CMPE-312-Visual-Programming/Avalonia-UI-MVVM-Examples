using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia_UI_MVVM_Examples.Models;

public partial class NumberListGenerator:ObservableObject
{
    [ObservableProperty] 
    private ObservableCollection<int> _numbers = new ObservableCollection<int>();


    public void GenerateNumbers()
    {
        Numbers.Clear();
        for (int i = 0; i < 10; i++)
        {
            Numbers.Add(Random.Shared.Next(0, 100));
        }
    }

    public void SortNumbers(bool ascending = true)
    {
        Numbers = new ObservableCollection<int>(
            ascending?Numbers.OrderBy(x => x):Numbers.OrderByDescending(x => x)
        );
    }
}