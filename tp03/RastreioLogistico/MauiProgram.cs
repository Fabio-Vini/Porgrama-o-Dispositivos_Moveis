using Microsoft.Extensions.Logging;
using RastreioLogistico.Services;
using RastreioLogistico.ViewModels;
using RastreioLogistico.Views;

namespace RastreioLogistico;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();

		// Registra o serviço responsável pela busca dos pacotes.
		builder.Services.AddSingleton<RastreamentoService>();

		// Registra as ViewModels.
		builder.Services.AddTransient<InicioViewModel>();
		builder.Services.AddTransient<ResultadoViewModel>();

		// Registra as páginas.
		builder.Services.AddTransient<InicioPage>();
		builder.Services.AddTransient<ResultadoPage>();

		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
