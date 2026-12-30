using System.Threading.Tasks;
using Avalonia.Controls;

namespace PS5UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

         WindowState = WindowState.FullScreen;

         Opened += async (_, _) => await PlayIntroAsync();
    }

     private async Task PlayIntroAsync()
     {
         // Fade-in
         Logo.Opacity = 1.0;

        await Task.Delay(200);

        Logo.Opacity = 0.0;

     }
}
