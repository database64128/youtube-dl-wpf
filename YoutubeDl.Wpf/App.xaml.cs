using ReactiveUI.Builder;
using System.Windows;

namespace YoutubeDl.Wpf;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public App()
    {
        RxAppBuilder.CreateReactiveUIBuilder()
            .WithWpf()
            .RegisterGeneratedViews()
            .BuildApp();
    }
}
