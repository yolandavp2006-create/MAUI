using MVVM.ViewModels;
namespace MVVM.View;

public partial class CommandView : ContentPage
{
	public CommandView()
	{
		InitializeComponent();
		BindingContext = new CommandViewModel();
	}
}