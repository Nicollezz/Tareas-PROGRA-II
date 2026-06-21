using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AreaRectanguloApp.Models;

namespace AreaRectanguloApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private double _base;

    [ObservableProperty]
    private double _altura;

    [ObservableProperty]
    private double _resultado;

    [RelayCommand]
    private void Calcular()
    {
        Resultado = Base * Altura;
    }
}