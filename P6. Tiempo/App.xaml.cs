using Microsoft.Extensions.DependencyInjection;

namespace P6._Tiempo {
    public partial class App : Application {
        public App() {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState) {
            return new Window(new AppShell());
        }
    }
}