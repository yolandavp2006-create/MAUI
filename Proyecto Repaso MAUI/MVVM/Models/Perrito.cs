using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_Repaso_MAUI.MVVM.Models {
    [AddINotifyPropertyChangedInterface]
    public class Perrito {
        public string Imagen { get; set; }
        public string Nombre { get; set; }
        public string Raza { get; set; }
        public bool Adoptado { get; set; }
    }
}
