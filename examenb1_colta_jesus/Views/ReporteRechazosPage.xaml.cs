using examenb1_colta_jesus.Data;

namespace examenb1_colta_jesus.Views;

public partial class ReporteRechazosPage : ContentPage
{
    private Bonches _bonchesRepo;

    public ReporteRechazosPage()
    {
        InitializeComponent();
        _bonchesRepo = new Bonches(App.Db.Connection);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var rechazados = _bonchesRepo.LeerRechazados();
        lblTotalRechazos.Text = $"Total bonches rechazados: {rechazados.Count}";
        lvRechazos.ItemsSource = rechazados;
    }
}