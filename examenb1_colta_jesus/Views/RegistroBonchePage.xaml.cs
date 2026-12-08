using examenb1_colta_jesus.Data;
using examenb1_colta_jesus.Models;

namespace examenb1_colta_jesus.Views;

public partial class RegistroBonchePage : ContentPage
{
    private int _cajaId;
    private int? _boncheId;
    private Bonches _bonchesRepo;
    private Variedades _variedadesRepo;
    private List<Variedad> _listaVariedades;

    public RegistroBonchePage(int cajaId, int? boncheId = null)
    {
        InitializeComponent();
        _cajaId = cajaId;
        _boncheId = boncheId;
        _bonchesRepo = new Bonches(App.Db.Connection);
        _variedadesRepo = new Variedades(App.Db.Connection);

        CargarVariedades();
        if (_boncheId.HasValue)
        {
            Title = "Editar Bonche";
            CargarBoncheExistente(_boncheId.Value);
        }
    }

    private void CargarVariedades()
    {
        _listaVariedades = _variedadesRepo.Leer();
        pckVariedad.Items.Clear();

        foreach (Variedad v in _listaVariedades)
        {
            pckVariedad.Items.Add(v.NombreCompleto);
        }
    }

    private void CargarBoncheExistente(int id)
    {
        Bonche b = _bonchesRepo.LeerPorId(id);
        if (b == null) return;

        int indice = _listaVariedades.FindIndex(v => v.Id == b.VariedadId);
        if (indice >= 0)
        {
            pckVariedad.SelectedIndex = indice;
        }

        txtBloque.Text = b.Bloque;
        txtCosechador.Text = b.Cosechador;
        txtLongitud.Text = b.LongitudCm.ToString();
        chkRechazado.IsChecked = b.Rechazado;
        txtCausaRechazo.Text = b.CausaRechazo;
    }

    private void OnLongitudChanged(object sender, TextChangedEventArgs e)
    {
        if (int.TryParse(txtLongitud.Text, out int cm))
        {
            int tallos = cm >= 80 ? 20 : 25;
            lblTallosCalculados.Text = $"Tallos por bonche: {tallos}";
        }
        else
        {
            lblTallosCalculados.Text = "Tallos por bonche: -";
        }
    }

    private void OnRechazadoChanged(object sender, CheckedChangedEventArgs e)
    {
        panelRechazo.IsVisible = e.Value;
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        try
        {
            if (pckVariedad.SelectedIndex < 0)
                throw new Exception("Seleccione una variedad.");

            if (!int.TryParse(txtLongitud.Text, out int longitudCm))
                throw new Exception("Ingrese una longitud válida en centímetros.");

            Variedad variedadSeleccionada = _listaVariedades[pckVariedad.SelectedIndex];

            var bonche = new Bonche
            {
                Id = _boncheId ?? 0,
                CajaId = _cajaId,
                VariedadId = variedadSeleccionada.Id,
                Bloque = txtBloque.Text?.Trim(),
                Cosechador = txtCosechador.Text?.Trim(),
                LongitudCm = longitudCm,
                Rechazado = chkRechazado.IsChecked,
                CausaRechazo = chkRechazado.IsChecked ? txtCausaRechazo.Text?.Trim() : null
            };

            if (_boncheId.HasValue)
                _bonchesRepo.Actualizar(bonche);
            else
                _bonchesRepo.Insertar(bonche);

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error de Validación", ex.Message, "OK");
        }
    }
}