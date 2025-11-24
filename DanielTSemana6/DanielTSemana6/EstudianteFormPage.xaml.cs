using DanielTSemana6.Models;
using DanielTSemana6.Services;

namespace DanielTSemana6;

public partial class EstudianteFormPage : ContentPage
{
    private readonly EstudianteApiService _apiService;
    private readonly bool _esEdicion;
    private readonly Estudiante? _estudianteOriginal;

    // crear nuevo
    public EstudianteFormPage(EstudianteApiService apiService)
    {
        InitializeComponent();

        _apiService = apiService;
        _esEdicion = false;
        _estudianteOriginal = null;

        TituloLabel.Text = "Nuevo Estudiante";
        CodigoEntry.IsVisible = false;
    }

    // editar
    public EstudianteFormPage(EstudianteApiService apiService, Estudiante estudiante)
    {
        InitializeComponent();

        _apiService = apiService;
        _esEdicion = true;
        _estudianteOriginal = estudiante;

        TituloLabel.Text = "Editar Estudiante";

        CodigoEntry.Text = estudiante.codigo.ToString();
        NombreEntry.Text = estudiante.nombre;
        ApellidoEntry.Text = estudiante.apellido;
        EdadEntry.Text = estudiante.edad.ToString();
    }

    private async void OnGuardarClick(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
            string.IsNullOrWhiteSpace(ApellidoEntry.Text) ||
            string.IsNullOrWhiteSpace(EdadEntry.Text))
        {
            await DisplayAlert("Aviso", "Todos los campos son obligatorios.", "OK");
            return;
        }

        if (!int.TryParse(EdadEntry.Text, out int edad))
        {
            await DisplayAlert("Aviso", "Edad debe ser un número.", "OK");
            return;
        }

        var est = new Estudiante
        {
            nombre = NombreEntry.Text.Trim(),
            apellido = ApellidoEntry.Text.Trim(),
            edad = edad
        };

        bool ok;

        if (_esEdicion && _estudianteOriginal != null)
        {
            est.codigo = _estudianteOriginal.codigo;
            ok = await _apiService.UpdateEstudianteAsync(est);

            if (!ok)
            {
                await DisplayAlert("Error", "No se pudo actualizar.", "OK");
                return;
            }

            await DisplayAlert("OK", "Estudiante actualizado correctamente.", "Aceptar");
        }
        else
        {
            ok = await _apiService.CreateEstudianteAsync(est);

            if (!ok)
            {
                await DisplayAlert("Error", "No se pudo crear.", "OK");
                return;
            }

            await DisplayAlert("OK", "Estudiante creado correctamente.", "Aceptar");
        }

        // Volver a la lista
        await Navigation.PopAsync();
    }

    private async void OnCancelarClick(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
