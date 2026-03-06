using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Postgresql_E1.Models;

namespace Postgresql_E1.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly AppDbContext _context;
    private int? _editandoId = null;

    [ObservableProperty]
    private string greeting = "Welcome to Avalonia!";

    [ObservableProperty]
    private string nombre = "";

    [ObservableProperty]
    private string precio = "";

    [ObservableProperty]
    private string descripcion = "";

    [ObservableProperty]
    private string botonTexto = "Agregar";

    [ObservableProperty]
    private string mensajeError = "";

    public ObservableCollection<Producto> Items { get; } =
        new ObservableCollection<Producto>();

    public MainWindowViewModel(AppDbContext context)
    {
        _context = context;
        CargarProductosCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task CargarProductos()
    {
        try
        {
            Items.Clear();
            var lista = await _context.Productos.ToListAsync();
            foreach (var p in lista)
                Items.Add(p);
            Greeting = $"Cargados {Items.Count} productos de PostgreSQL";
        }
        catch (Exception ex)
        {
            Greeting = $"Error BD: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task Agregar()
    {
        if (!ValidarCampos(out var precioDecimal))
            return;

        try
        {
            MensajeError = "";

            if (_editandoId.HasValue)
            {
                var p = await _context.Productos.FindAsync(_editandoId.Value);
                if (p == null)
                {
                    MensajeError = "El producto ya no existe en la base de datos.";
                    Greeting = MensajeError;
                    return;
                }

                p.Nombre = Nombre.Trim();
                p.Precio = precioDecimal;
                p.Descripcion = Descripcion.Trim();
                await _context.SaveChangesAsync();
                Greeting = "Producto actualizado correctamente.";
                _editandoId = null;
                BotonTexto = "Agregar";
            }
            else
            {
                var producto = new Producto
                {
                    Nombre = Nombre.Trim(),
                    Precio = precioDecimal,
                    Descripcion = Descripcion.Trim()
                };
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();
                Greeting = "Producto agregado correctamente.";
            }

            Nombre = "";
            Precio = "";
            Descripcion = "";
            await CargarProductosCommand.ExecuteAsync(null);
        }
        catch (Exception ex)
        {
            Greeting = $"Error: {ex.Message}";
        }
    }

    private bool ValidarCampos(out decimal precioDecimal)
    {
        precioDecimal = 0;
        MensajeError = "";
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            MensajeError = "El nombre del producto es obligatorio.";
            Greeting = MensajeError;
            return false;
        }
        if (Nombre.Trim().Length < 3)
        {
            MensajeError = "El nombre debe tener al menos 3 caracteres.";
            Greeting = MensajeError;
            return false;
        }
        if (Nombre.Trim().Length > 100)
        {
            MensajeError = "El nombre no puede superar los 100 caracteres.";
            Greeting = MensajeError;
            return false;
        }
        if (string.IsNullOrWhiteSpace(Precio))
        {
            MensajeError = "El precio es obligatorio.";
            Greeting = MensajeError;
            return false;
        }
        if (!decimal.TryParse(Precio, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out precioDecimal))
        {
            MensajeError = "El precio debe ser un número válido (ej. 19.99).";
            Greeting = MensajeError;
            return false;
        }
        if (precioDecimal <= 0)
        {
            MensajeError = "El precio debe ser mayor a cero.";
            Greeting = MensajeError;
            return false;
        }
        if (precioDecimal > 9_999_999.99m)
        {
            MensajeError = "El precio no puede superar 9,999,999.99.";
            Greeting = MensajeError;
            return false;
        }
        if (Descripcion != null && Descripcion.Trim().Length > 500)
        {
            MensajeError = "La descripción no puede superar los 500 caracteres.";
            Greeting = MensajeError;
            return false;
        }

        return true;
    }

    [RelayCommand]
    private void Editar(Producto producto)
    {
        _editandoId = producto.Id;
        Nombre = producto.Nombre;
        Precio = producto.Precio.ToString();
        Descripcion = producto.Descripcion;
        BotonTexto = "Guardar cambios";
        Greeting = $"Editando: {producto.Nombre}";
    }

    [ObservableProperty]
    private bool mostrarPopupEliminar = false;

    [ObservableProperty]
    private Producto? productoAEliminar = null;

    [RelayCommand]
    private void Eliminar(Producto producto)
    {
        ProductoAEliminar = producto;
        MostrarPopupEliminar = true;
    }

    [RelayCommand]
    private async Task ConfirmarEliminar()
    {
        if (ProductoAEliminar == null) return;
        try
        {
            _context.Productos.Remove(ProductoAEliminar);
            await _context.SaveChangesAsync();
            Items.Remove(ProductoAEliminar);
            Greeting = "Producto eliminado correctamente.";
        }
        catch (Exception ex)
        {
            Greeting = $"Error al eliminar: {ex.Message}";
        }
        finally
        {
            ProductoAEliminar = null;
            MostrarPopupEliminar = false;
        }
    }

    [RelayCommand]
    private void CancelarEliminar()
    {
        ProductoAEliminar = null;
        MostrarPopupEliminar = false;
    }
}
