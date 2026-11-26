using Microsoft.Extensions.DependencyInjection;
using Practica_8._Administrador_de_Tareas.MVVM.Views;

namespace Practica_8._Administrador_de_Tareas {
    public partial class App : Application {
        public App() {
            InitializeComponent();

            MainPage = new NavigationPage(new MisTareas())
            {
                BarBackgroundColor = Color.FromArgb("#512BD4"),
                BarTextColor = Colors.White
            };
        }

        protected override Window CreateWindow(IActivationState? activationState) {
            return new Window(MainPage);
        }
    }
}