using PropertyChanged;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Practica_8._Administrador_de_Tareas.MVVM.Models {
    internal enum Categoria {
        CursoNetMaui,
        Tutoriales,
        Compras
    }
    [AddINotifyPropertyChangedInterface]
    internal class Tarea : INotifyPropertyChanged {
        public static int Id { get; set; } = 0;
        public string Texto { get; set; }
        public Categoria Categoria { get; set; }
        public bool Completada { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;

        public Tarea(string texto, Categoria categoria) {
            Id++;
            Texto = texto;
            Categoria = categoria;
            Completada = false;
        }

        public Tarea(string texto, Categoria categoria, bool completada) {
            Id++;
            Texto = texto;
            Categoria = categoria;
            Completada = completada;
        }
    }
}
