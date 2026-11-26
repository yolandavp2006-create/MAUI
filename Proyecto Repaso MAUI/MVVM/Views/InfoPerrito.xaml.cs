using Proyecto_Repaso_MAUI.MVVM.ViewModels;

namespace Proyecto_Repaso_MAUI.MVVM.Views;

public partial class InfoPerrito : ContentPage
{
    public PerritoViewModel Vm { get; set; }
    public InfoPerrito(PerritoViewModel vm)
	{
        InitializeComponent();
        Vm = vm;
        BindingContext = vm;
    }
}