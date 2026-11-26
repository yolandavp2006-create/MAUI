using Practica_8._Administrador_de_Tareas.MVVM.ViewModels;

namespace Practica_8._Administrador_de_Tareas.MVVM.Views;

public partial class MisTareas : ContentPage
{
	public MisTareas()
	{
		InitializeComponent();
		BindingContext = new MisTareasViewModel();
	}
}