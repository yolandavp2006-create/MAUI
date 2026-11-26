using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Proyecto_Repaso_MAUI.Converters {
    internal class BoolToColor : IValueConverter {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
            var adoptado = (bool)value;

            if (adoptado) {
                return Colors.Green;
            } else {
                return Colors.DarkRed;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
            throw new NotImplementedException();
        }
    }
}
