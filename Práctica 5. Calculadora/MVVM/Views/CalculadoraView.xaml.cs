using Práctica_5._Calculadora.MVVM.ViewModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace Práctica_5._Calculadora.MVVM.Views;

public partial class CalculadoraView : ContentPage
{
	public CalculadoraView()
	{
		InitializeComponent();

		var viewModel = new CalculadoraViewModel();
		BindingContext = viewModel;
	}
}