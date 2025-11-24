using DanielTSemana6.Models;
using DanielTSemana6.Services;

namespace DanielTSemana6;

public partial class MainPage : ContentPage
{
    private readonly EstudianteApiService _apiService;
    private Estudiante? _estudianteSeleccionado;

    public MainPage()
    {
        InitializeComponent();
        _apiService = new EstudianteApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarEstudiantesAsync();
    }

    private async Task CargarEstudiantesAsync()
    {
        try
        {
            var lista = await _apiService.GetEstudiantesAsync();
            EstudiantesCollection.ItemsSource = lista;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo cargar la lista: {ex.Message}", "OK");
        }
    }

    // Selección en la tabla
    private void OnSeleccionChanged(object sender, SelectionChangedEventArgs e)
    {
        _estudianteSeleccionado = e.CurrentSelection.FirstOrDefault() as Estudiante;
    }

    // Nuevo
    private async void OnNuevoClick(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EstudianteFormPage(_apiService));
    }

    // Editar
    private async void OnEditarClick(object sender, EventArgs e)
    {
        if (_estudianteSeleccionado == null)
        {
            await DisplayAlert("Aviso", "Seleccione un estudiante para editar.", "OK");
            return;
        }

        await Navigation.PushAsync(new EstudianteFormPage(_apiService, _estudianteSeleccionado));
    }

    // Eliminar
    private async void OnEliminarClick(object sender, EventArgs e)
    {
        if (_estudianteSeleccionado == null)
        {
            await DisplayAlert("Aviso", "Seleccione un estudiante para eliminar.", "OK");
            return;
        }

        bool confirmar = await DisplayAlert(
            "Confirmar",
            $"¿Eliminar al estudiante {_estudianteSeleccionado.nombre}?",
            "Sí", "No");

        if (!confirmar) return;

        var ok = await _apiService.DeleteEstudianteAsync(_estudianteSeleccionado.codigo);

        if (ok)
        {
            await DisplayAlert("OK", "Estudiante eliminado.", "Aceptar");
            _estudianteSeleccionado = null;
            await CargarEstudiantesAsync();
        }
        else
        {
            await DisplayAlert("Error", "No se pudo eliminar.", "OK");
        }
    }
}
