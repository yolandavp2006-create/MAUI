using PropertyChanged;
using Proyecto_Repaso_MAUI.MVVM.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Proyecto_Repaso_MAUI.MVVM.ViewModels {
    [AddINotifyPropertyChangedInterface]
    public class PerritoViewModel {
        public List<Perrito> Perritos { get; set; }
        public Perrito PerritoSeleccionado { get; set; }
        public Command AdoptarCommand { get; }

        public PerritoViewModel() {
            Perritos = [
                new Perrito{Imagen="golden.jpg", Nombre= "Max", Raza="Golden Retriever", Adoptado= false},
                new Perrito{Imagen="pastoraleman.jpg", Nombre= "Draco", Raza="Pastor Alemán", Adoptado= false},
                new Perrito{Imagen="shihtzu.jpg", Nombre= "Dama", Raza="Shih Tzu", Adoptado= true},
                new Perrito{Imagen="bordercollie.jpg", Nombre= "Manchitas", Raza="Border Collie", Adoptado= true},
                new Perrito{Imagen="bodeguero.jpg", Nombre= "Patita", Raza="Bodeguero Andaluz", Adoptado= false},
                ];
            
            AdoptarCommand = new Command(() => {
                PerritoSeleccionado.Adoptado = true;
            });
        }
    }
}
