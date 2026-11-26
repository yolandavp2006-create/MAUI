using Microsoft.Extensions.DependencyInjection;
using Práctica_5._Calculadora.MVVM.Views;

namespace Práctica_5._Calculadora {
    public partial class App : Application {
        public App() {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState) {
            return new Window(new CalculadoraView());
        }
    }
}