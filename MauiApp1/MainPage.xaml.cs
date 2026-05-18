using MauiApp1.ViewModels;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
    //  to dodane te VM
    public MainPage(DecoderViewModel VM)
    {
        InitializeComponent();
        //  to dodane
        BindingContext = VM;
    }

}
