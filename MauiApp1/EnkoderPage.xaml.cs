using MauiApp1.ViewModels;

namespace MauiApp1;

public partial class EnkoderPage : ContentPage
{
    public EnkoderPage(EncoderViewModel VM)
    {
        InitializeComponent();
        //  to dodane
        BindingContext = VM;
    }
}