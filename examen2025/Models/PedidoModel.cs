using System.ComponentModel.DataAnnotations;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;

namespace examen2025.Models;

public partial class PedidoModel : ObservableValidator
{
    [ObservableProperty] private string _tipo = string.Empty;
    [ObservableProperty] private string _tamano = string.Empty;
    [ObservableProperty] private string _masa = string.Empty;
    [ObservableProperty] private string _iextra1 = string.Empty;
    [ObservableProperty] private string _iextra2 = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio")] [ObservableProperty]
    private string _nombre = string.Empty;

    [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
    [Required(ErrorMessage = "El email es obligatorio")]
    [ObservableProperty]
    private string _email = string.Empty;
    
    [ObservableProperty]
    [Required(ErrorMessage = "El telefono es obligatorio")]
    [Phone(ErrorMessage = "Telefono no es válido")]
    private string _telefono=string.Empty;
    
    private string _confirmarTelefono = string.Empty;
    [Required(ErrorMessage = "Confirma el Telefono")]
    [Phone(ErrorMessage = "Telefono no es válido")]
    [Compare("Telefono", ErrorMessage = "Los teléfonos no coinciden")]
    public string ConfirmarTelefono
    {
        get => _confirmarTelefono;
        set => SetProperty(ref _confirmarTelefono, value, true);
    }

    [ObservableProperty] AvaloniaList<EntrantesModel> _entrantes = new();
    
    public bool Validate()
    {
        ValidateAllProperties();
        return !HasErrors;
    }
}