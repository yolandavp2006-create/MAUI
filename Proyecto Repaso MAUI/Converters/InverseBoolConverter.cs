using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Proyecto_Repaso_MAUI.Converters {
    internal class InverseBoolConverter : IValueConverter {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
            return !(bool)value;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
            return !(bool)value;
        }
    }
}
