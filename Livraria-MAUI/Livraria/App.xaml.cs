using Livraria.Pages;

namespace Livraria;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;

        MainPage = new NavigationPage(new ListaPage())
        {
            BarBackgroundColor = Color.FromArgb("#1B5560"),
            BarTextColor = Colors.White
        };
    }
}
