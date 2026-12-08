using examenb1_colta_jesus.Data;
using examenb1_colta_jesus.Views;
using Microsoft.Extensions.DependencyInjection;

namespace examenb1_colta_jesus
{
    public partial class App : Application
    {

        public static FloricolaBDD Db { get; private set; }

        public App()
        {
            InitializeComponent();
            Db = new FloricolaBDD("floricola.db");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new ListaCajasPage()));
        }
    }
}