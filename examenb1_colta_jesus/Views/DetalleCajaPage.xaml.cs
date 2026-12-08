using examenb1_colta_jesus.Data;
using examenb1_colta_jesus.Models;

namespace examenb1_colta_jesus.Views;

public partial class DetalleCajaPage : ContentPage
{
    private int _cajaId;
    private Cajas _cajasRepo;
    private Bonches _bonchesRepo;
    private Caja _cajaActual;

    public DetalleCajaPage(int cajaId)
    {
        InitializeComponent();
        _cajaId = cajaId;
        _cajasRepo = new Cajas(App.Db.Connection);
        _bonchesRepo = new Bonches(App.Db.Connection);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarDatos();
    }

    private void CargarDatos()
    {
        _cajaActual = _cajasRepo.LeerPorId(_cajaId);
        if (_cajaActual == null) return;

        int maxBonches = _cajaActual.TipoCaja == "QB" ? 4 : 8;
        lblTituloCaja.Text = $"Caja: {_cajaActual.CodigoEtiqueta} ({_cajaActual.TipoCaja} - Máx {maxBonches})";
        lblClienteEstado.Text = $"Cliente: {_cajaActual.Cliente} | Estado: {_cajaActual.Estado}";

        if (!string.IsNullOrWhiteSpace(_cajaActual.MotivoReapertura))
        {
            lblMotivoReapertura.Text = $"Última reapertura: {_cajaActual.MotivoReapertura}";
            lblMotivoReapertura.IsVisible = true;
        }
        else
        {
            lblMotivoReapertura.IsVisible = false;
        }

        // Resumen en tiempo real (Regla 4)
        var resumen = _cajasRepo.ObtenerResumen(_cajaId);
        lblBonches.Text = $"Bonches: {resumen.TotalBonchesValidos}/{maxBonches}";
        lblTallos.Text = $"Tallos: {resumen.TotalTallos}";
        lblVariedades.Text = $"Variedades: {resumen.VariedadesDistintas}";

        bool estaArmando = _cajaActual.Estado == "Armando";
        btnAgregarBonche.IsEnabled = estaArmando;
        btnCerrarCaja.IsEnabled = estaArmando;
        btnReabrirCaja.IsEnabled = !estaArmando;

        lvBonches.ItemsSource = _bonchesRepo.LeerPorCaja(_cajaId);
    }

    private async void OnBoncheTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is Bonche bonche)
        {
            lvBonches.SelectedItem = null;

            if (_cajaActual.Estado == "Cerrada")
            {
                await DisplayAlert("Caja Cerrada", "Debe reabrir la caja antes de editar o eliminar un bonche.", "OK");
                return;
            }

            string accion = await DisplayActionSheet("Opciones del Bonche", "Cancelar", null, "Editar", "Eliminar");

            if (accion == "Editar")
            {
                await Navigation.PushAsync(new RegistroBonchePage(_cajaId, bonche.Id));
            }
            else if (accion == "Eliminar")
            {
                bool confirmar = await DisplayAlert("Confirmar", "¿Eliminar este bonche?", "Sí", "No");
                if (!confirmar) return;

                try
                {
                    _bonchesRepo.Eliminar(bonche.Id);
                    CargarDatos();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", ex.Message, "OK");
                }
            }
        }
    }

    private async void OnAgregarBoncheClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegistroBonchePage(_cajaId));
    }

    private async void OnCerrarCajaClicked(object sender, EventArgs e)
    {
        try
        {
            _cajasRepo.CerrarCaja(_cajaId);
            await DisplayAlert("Éxito", "La caja ha sido cerrada correctamente.", "OK");
            CargarDatos();
        }
        catch (Exception ex)
        {
            await DisplayAlert("No se puede cerrar", ex.Message, "OK");
        }
    }

    private async void OnReabrirCajaClicked(object sender, EventArgs e)
    {
        string motivo = await DisplayPromptAsync("Reabrir Caja", "Ingrese el motivo obligatorio de reapertura:");
        if (motivo == null) return;

        try
        {
            _cajasRepo.ReabrirCaja(_cajaId, motivo);
            await DisplayAlert("Caja Reabierta", "Ahora puede modificar la caja.", "OK");
            CargarDatos();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Validación", ex.Message, "OK");
        }
    }
}