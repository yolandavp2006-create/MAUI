using Proyecto_Repaso_MAUI.MVVM.ViewModels;

namespace Proyecto_Repaso_MAUI.MVVM.Views;

public partial class ListaAdopciones : ContentPage
{
    public PerritoViewModel vm { get; set; }
    public ListaAdopciones() {
		InitializeComponent();
        vm = new PerritoViewModel();
        BindingContext = vm;
	}

    private async void CollectionView_SelectionChanged(object sender, EventArgs e) {
        await Navigation.PushAsync(new InfoPerrito(vm));
    }
}