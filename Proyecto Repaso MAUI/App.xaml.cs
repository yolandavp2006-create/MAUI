using Microsoft.Extensions.DependencyInjection;

namespace Proyecto_Repaso_MAUI {
    public partial class App : Application {
        public App() {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState) {
            return new Window(new NavigationPage(new MVVM.Views.ListaAdopciones()));
        }
    }
}