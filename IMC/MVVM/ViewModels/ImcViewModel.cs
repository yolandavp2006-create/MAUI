using PropertyChanged;
using ProyectoIMC.MVVM.Models;
using System.ComponentModel.PropertyEventHandler;

namespace ProyectoIMC.MVVM.ViewModels {
    [AddINotifyPropertyChangedInterface]
    public class ImcViewModel : INotifyPropertyChanged {
        public event PropertyChangingEventHandler PropertyChanged;
        public IMC imc { get; set; }

        public ImcViewModel() {
            imc = new IMC(70.0f, 175.0f);
        }

        public double Peso {
            get => imc.Peso;
            set {
                if (imc.Peso != value) {
                    imc.Peso = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(imc));
                    OnPropertyChanged(nameofColorImc));
                }
            }
        }
    }
}
