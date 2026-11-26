using PropertyChanged;
using System;

namespace ProyectoIMC.MVVM.Models {
    [AddINotifyPropertyChangedInterface]
    public class IMC {
        public float Peso { get; set; }
        public float Estatura { get; set; }

        public float Resultado => calcularImc();

        public IMC(float peso, float estatura) {
            Peso = peso;
            Estatura = estatura;
        }

        public float calcularImc() {
            return Peso * Estatura;
        }
    }
}
