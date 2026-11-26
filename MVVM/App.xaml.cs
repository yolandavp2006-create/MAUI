using Microsoft.Extensions.DependencyInjection;
using MVVM.View;

namespace MVVM {
    public partial class App : Application {
        public App() {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState) {
            return new Window(new CommandView());
        }
    }
}