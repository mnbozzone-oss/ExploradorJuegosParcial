using ExploradorJuegos.ViewModels;

namespace ExploradorJuegos.Views;

public partial class FavoritosPage : ContentPage
{
    public FavoritosPage(FavoritosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
