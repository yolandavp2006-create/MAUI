using ProyectoIMC.MVVM.Views;
using Microsoft.Extensions.DependencyInjection;

namespace ProyectoIMC {
    public partial class App : Application {
        public App() {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState) {
            return new Window(new ImcView());
        }
    }
}