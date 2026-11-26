using PropertyChanged;

namespace Practica_8._Administrador_de_Tareas.MVVM.Models;

[AddINotifyPropertyChangedInterface]
internal class CategoriaInfo {
    public Categoria Tipo { get; set; }
    public string Nombre { get; set; }
    public Color Color { get; set; }
    public int TotalTareas { get; set; }
    public int TareasCompletadas { get; set; }

    public double Progreso => TotalTareas == 0 ? 0 : (double)TareasCompletadas / TotalTareas;
}