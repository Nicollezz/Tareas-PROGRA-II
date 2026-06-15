using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using ProveedoresApps.Models;
using ProveedoresApps.Services;

namespace ProveedoresApps.ViewModels;

public partial class ProveedorViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
{
    private readonly ProveedorService _service = new();

    public ObservableCollection<Proveedor> Proveedores { get; } = new();

    [ObservableProperty] private string _nombre;
    [ObservableProperty] private string _rtn;

    [RelayCommand]
    private async Task CargarProveedores()
    {
        var lista = await _service.GetProveedoresAsync();
        Proveedores.Clear();
        foreach (var item in lista)
        {
            Proveedores.Add(item);
        }
    }

    [RelayCommand]
    private async Task Agregar()
    {
        var nuevo = new Proveedor { Nombre = Nombre, Rtn = Rtn };
        await _service.SaveProveedorAsync(nuevo);
        await CargarProveedores(); // Refrescamos la lista
    }
}