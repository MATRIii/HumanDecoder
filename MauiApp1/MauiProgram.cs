using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using MauiApp1.ViewModels;

namespace MauiApp1
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            }).UseMauiCommunityToolkit();
#if DEBUG
            builder.Logging.AddDebug();
#endif      
//  to dodane
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<EnkoderPage>();
            builder.Services.AddTransient<DecoderViewModel>();
            builder.Services.AddTransient<EncoderViewModel>();
            //
            return builder.Build();
        }
    }
}