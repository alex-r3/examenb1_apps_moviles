using examenb1_colta_jesus.Data;
using examenb1_colta_jesus.Models;

namespace examenb1_colta_jesus.Views;

public partial class ListaCajasPage : ContentPage
{

    private Cajas _cajasRepo;

    public ListaCajasPage()
    {
        InitializeComponent();
        _cajasRepo = new Cajas(App.Db.Connection);
        pckTipoCaja.SelectedIndex = 0;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        lvCajas.ItemsSource = _cajasRepo.Leer();
    }

    private async void OnCrearCajaClicked(object sender, EventArgs e)
    {
        try
        {
            var nuevaCaja = new Caja
            {
                Cliente = txtCliente.Text?.Trim(),
                CodigoEtiqueta = txtCodigo.Text?.Trim(),
                TipoCaja = pckTipoCaja.SelectedItem?.ToString() ?? "QB"
            };

            _cajasRepo.Insertar(nuevaCaja);

            txtCliente.Text = string.Empty;
            txtCodigo.Text = string.Empty;
            lvCajas.ItemsSource = _cajasRepo.Leer();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Validación", ex.Message, "OK");
        }
    }

    private async void OnCajaTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is Caja cajaSeleccionada)
        {
            lvCajas.SelectedItem = null;
            await Navigation.PushAsync(new DetalleCajaPage(cajaSeleccionada.Id));
        }
    }

    private async void OnReporteRechazosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReporteRechazosPage());
    }

}