using Práctica_5._Calculadora.MVVM.Models;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Práctica_5._Calculadora.MVVM.ViewModels {
    [AddINotifyPropertyChangedInterface]
    public class CalculadoraViewModel {
        public Calculadora Calc { get; set; }

        public CalculadoraViewModel() {
            Calc = new Calculadora();
        }

    }
}
