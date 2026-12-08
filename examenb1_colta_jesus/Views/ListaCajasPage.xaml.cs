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
        CargarCajas();
    }

    private void CargarCajas()
    {
        contenedorCajas.Children.Clear();
        List<Caja> lista = _cajasRepo.Leer();

        if (lista.Count == 0)
        {
            contenedorCajas.Children.Add(new Label
            {
                Text = "No hay cajas registradas.",
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Colors.Gray,
                Margin = new Thickness(0, 20)
            });
            return;
        }

        foreach (Caja caja in lista)
        {
            var frame = new Frame
            {
                Padding = 12,
                CornerRadius = 8,
                BorderColor = Colors.LightGray
            };

            var grid = new Grid
            {
                ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = GridLength.Star },
                        new ColumnDefinition { Width = GridLength.Auto }
                    }
            };

            var infoStack = new VerticalStackLayout { Spacing = 3 };
            infoStack.Children.Add(new Label { Text = caja.CodigoEtiqueta, FontAttributes = FontAttributes.Bold, FontSize = 16 });
            infoStack.Children.Add(new Label { Text = $"Cliente: {caja.Cliente}", FontSize = 14 });
            infoStack.Children.Add(new Label { Text = $"Tipo: {caja.TipoCaja} | Estado: {caja.Estado}", FontSize = 12, TextColor = caja.Estado == "Cerrada" ? Colors.Red : Colors.Green });

            var btnAbrir = new Button
            {
                Text = "Abrir",
                VerticalOptions = LayoutOptions.Center
            };
            btnAbrir.Clicked += async (s, e) =>
            {
                await Navigation.PushAsync(new DetalleCajaPage(caja.Id));
            };

            grid.Add(infoStack, 0, 0);
            grid.Add(btnAbrir, 1, 0);
            frame.Content = grid;

            contenedorCajas.Children.Add(frame);
        }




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
            CargarCajas();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Validación", ex.Message, "OK");
        }
    }

    private async void OnReporteRechazosClicked(object sender, EventArgs e)
    {
        // await Navigation.PushAsync(new ReporteRechazosPage());
    }

}