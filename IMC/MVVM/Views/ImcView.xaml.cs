using ProyectoIMC.MVVM.ViewModels;

namespace ProyectoIMC.MVVM.Views;

public partial class ImcView : ContentPage
{
    public ImcView()
    {
        InitializeComponent();
        BindingContext = new ImcViewModel();
    }
}