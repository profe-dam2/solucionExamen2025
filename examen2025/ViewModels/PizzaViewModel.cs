using System;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DialogHostAvalonia;
using examen2025.Models;
using examen2025.Views.Dialogs;

namespace examen2025.ViewModels;

public partial class PizzaViewModel : ViewModelBase
{
    [ObservableProperty] private EntrantesDialog _entrantesDialog;
    [ObservableProperty] private bool _isDialogOpen;
    [ObservableProperty] private PedidoModel _pedido = new();
    [ObservableProperty] private int _selectedIndex;
    [ObservableProperty] private string _msgPizza = string.Empty;
    [ObservableProperty] private bool _iextra2;
    [ObservableProperty] AvaloniaList<EntrantesModel> entrantes = new();

    [ObservableProperty]
    private Bitmap _imagenPizza = new(AssetLoader.Open(new Uri("avares://examen2025/Assets/caja.png")));

    [ObservableProperty] private AvaloniaList<string> _listaPizzas = new()
    {
        "Cuatro quesos", "Barbacoa", "Margarita"
    };

    [ObservableProperty] private AvaloniaList<string> _listaTamanos = new()
    {
        "Pequeña", "Mediana", "Familiar"
    };

    [ObservableProperty] private AvaloniaList<string> _listaMasas = new()
    {
        "Fina", "Clásica", "Borde relleno"
    };

    [ObservableProperty] private AvaloniaList<string> _listaExtras = new()
    {
        "Atún", "Beicon", "Queso", "Piña"
    };

    public PizzaViewModel()
    {
        var uri = new Uri("avares://examen2025/Assets/entrantes/bravas.png");
        Entrantes.Add(new() { ImagePath = new Bitmap(AssetLoader.Open(uri)), Name = "Bravas" });
        uri = new Uri("avares://examen2025/Assets/entrantes/alitas.png");
        Entrantes.Add(new() { ImagePath = new Bitmap(AssetLoader.Open(uri)), Name = "Alitas" });
        uri = new Uri("avares://examen2025/Assets/entrantes/ensalada.png");
        Entrantes.Add(new() { ImagePath = new Bitmap(AssetLoader.Open(uri)), Name = "Ensalada" });
        uri = new Uri("avares://examen2025/Assets/entrantes/hummus.png");
        Entrantes.Add(new() { ImagePath = new Bitmap(AssetLoader.Open(uri)), Name = "Hummus" });
        uri = new Uri("avares://examen2025/Assets/entrantes/nachos.png");
        Entrantes.Add(new() { ImagePath = new Bitmap(AssetLoader.Open(uri)), Name = "Nachos" });
    }

    [RelayCommand]
    private void IExtra2(bool check)
    {
        Iextra2 = check;
    }

    [RelayCommand]
    private void SelectPizza(string selectedPizza)
    {
        if (selectedPizza == "Cuatro quesos")
        {
            ImagenPizza = new(AssetLoader.Open(new Uri("avares://examen2025/Assets/cuatro_quesos.png")));
        }
        else if (selectedPizza == "Barbacoa")
        {
            ImagenPizza = new(AssetLoader.Open(new Uri("avares://examen2025/Assets/barbacoa.png")));
        }
        else if (selectedPizza == "Margarita")
        {
            ImagenPizza = new(AssetLoader.Open(new Uri("avares://examen2025/Assets/margarita.png")));
        }
    }

    [RelayCommand]
    private void IrADatos()
    {
        if (string.IsNullOrEmpty(Pedido.Tipo))
        {
            MsgPizza = "Debes indicar un tipo de pizza";
            return;
        }

        if (string.IsNullOrEmpty(Pedido.Masa))
        {
            MsgPizza = "Debes indicar una masa";
            return;
        }

        if (string.IsNullOrEmpty(Pedido.Tamano))
        {
            MsgPizza = "Debes indicar un tamaño";
            return;
        }

        if (!Iextra2)
        {
            Pedido.Iextra2 = "-";
        }

        if (!Pedido.Validate())
        {
            MsgPizza = "Revisa los campos marcados en rojo";
            return;
        }
        
        MsgPizza = "";
        OpenDialog();
        
    }

    [RelayCommand]
    private void IrAtras()
    {
        SelectedIndex = 0;
    }

    [RelayCommand]
    private void IrAPizza()
    {
        SelectedIndex = 0;
    }

    [RelayCommand]
    private void IrAResumen()
    {
        SelectedIndex = 1;
    }

    [RelayCommand]
    public void OpenDialog()
    {
        EntrantesDialog = new EntrantesDialog
        {
            DataContext = this
        };

        DialogHost.Show(EntrantesDialog, "EntrantesDialog");
    }

    [RelayCommand]
    private void NoMeInteresa()
    {
        Pedido.Entrantes = new AvaloniaList<EntrantesModel>();
        SelectedIndex = 1;
        DialogHost.Close("EntrantesDialog");
    }

    [RelayCommand]
    public void CloseDialog()
    {
        DialogHost.Close("EntrantesDialog");
        SelectedIndex = 0;
    }

    [RelayCommand]
    public void Aceptar()
    {
        DialogHost.Close("EntrantesDialog");
        SelectedIndex = 1;
    }
    
}