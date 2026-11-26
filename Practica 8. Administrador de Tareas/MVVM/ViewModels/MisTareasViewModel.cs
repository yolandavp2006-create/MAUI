using Practica_8._Administrador_de_Tareas.MVVM.Models;
using Practica_8._Administrador_de_Tareas.MVVM.Views;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace Practica_8._Administrador_de_Tareas.MVVM.ViewModels {
    [AddINotifyPropertyChangedInterface]
    internal class MisTareasViewModel {
        public List<Tarea> Tareas { get; set; }
        public List<CategoriaInfo> Categorias { get; set; }

        public MisTareasViewModel() {
            Tareas = new List<Tarea> {
                new Tarea (
                    "Actualizar ficheros",
                    Categoria.CursoNetMaui,
                    false
                ),
                new Tarea (
                    "Planear siguiente curso",
                    Categoria.CursoNetMaui,
                    true
                ),
                new Tarea (
                    "ASP.NET en YouTube",
                    Categoria.Tutoriales,
                    false
                ),
                new Tarea (
                    "XAML",
                    Categoria.Compras,
                    false
                )
            };

            foreach (var tarea in Tareas) {
                tarea.PropertyChanged += (sender, args) => ActualizarEstadisticas();
            }

            Categorias = new List<CategoriaInfo> { 
                new CategoriaInfo { Tipo = Categoria.CursoNetMaui, Nombre = "Curso .NET MAUI", Color = Colors.SpringGreen },
                new CategoriaInfo { Tipo = Categoria.Tutoriales, Nombre = "Tutoriales", Color = Colors.Coral },
                new CategoriaInfo { Tipo = Categoria.Compras, Nombre = "Compras", Color = Colors.Indigo }
            };

            ActualizarEstadisticas();
        }

        public void ActualizarEstadisticas() {
            foreach (var cat in Categorias) {
                cat.TotalTareas = Tareas.Count(t => t.Categoria == cat.Tipo);
                cat.TareasCompletadas = Tareas.Count(t => t.Categoria == cat.Tipo && t.Completada);
            }
        }

        public ICommand AgregarTareaCommand => new Command(async () => {
            await Application.Current.MainPage.Navigation.PushAsync(new AgregarTarea
            {
                BindingContext = this
            });
        });
    }
}
