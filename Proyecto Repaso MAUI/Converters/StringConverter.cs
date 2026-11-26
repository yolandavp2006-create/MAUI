using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Proyecto_Repaso_MAUI.Converters {
    internal class StringConverter : IValueConverter {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
           var adoptado = (bool)value;
            if (adoptado) {
                return "ADOPTADO";
            }
            else {
                return "NO ADOPTADO";
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
            var adoptado = value.ToString();
            if (adoptado == "ADOPTADO") {
                return true;
            }
            else {
                return false;
            }
        }
    }
}
