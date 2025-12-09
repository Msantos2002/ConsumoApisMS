using ConsumoApisMS.ViewModels;

namespace ConsumoApisMS;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel; 
    }
}
