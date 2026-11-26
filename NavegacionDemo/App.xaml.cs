using Microsoft.Extensions.DependencyInjection;

namespace NavegacionDemo {
    public partial class App : Application {
        public App() {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState) {
            return new Window(new AppShell());
        }
    }
}