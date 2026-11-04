
using Microsoft.Extensions.DependencyInjection;
using RastreioLogistico.Views;

namespace RastreioLogistico;

public partial class App : Application
{
    public App(IServiceProvider services)
    {
        InitializeComponent();

        MainPage = new NavigationPage(
            services.GetRequiredService<InicioPage>()
        );
    }
}
