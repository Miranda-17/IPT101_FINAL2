using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using System.IO;

using MirandaFramework;
using MirandaFramework.Commands;
using MirandaFramework.Queries;
using MirandaOrderSystem.Stores;
using MirandaOrderSystem.ViewModels;

namespace MirandaOrderSystem
{

	public partial class App : Application
	{
		private IHost? _host;


		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);


			_host = Host.CreateDefaultBuilder()
			.ConfigureAppConfiguration((ctx, config) =>
			{
				config.SetBasePath(Directory.GetCurrentDirectory());
				config.AddJsonFile("appsettings.json", false, true);
			})
			.ConfigureServices((ctx, services) =>
			{
				string? conn = ctx.Configuration.GetConnectionString("DefaultConnection");


				services.AddDbContext<OrderingDbContext>(opt => opt.UseSqlServer(conn, 
					sqlOptions => sqlOptions.EnableRetryOnFailure()));
				services.AddSingleton<OrderingDbContextFactory>();


				// Framework Handlers
				services.AddTransient<CreateOrderCommandHandler>();
				services.AddTransient<UpdateOrderCommandHandler>();
				services.AddTransient<DeleteOrderCommandHandler>();
				services.AddTransient<GetAllOrdersQueryHandler>();
				services.AddTransient<GetOrderByIdQueryHandler>();


				// WPF
				services.AddSingleton<OrderStore>();
				services.AddSingleton<MainViewModel>();
				services.AddSingleton(sp => new MirandaOrderSystem.MainWindow
				{
					DataContext = sp.GetRequiredService<MainViewModel>()
				});
			})
			.Build();


			_host.Start();
			_host.Services.GetRequiredService<MirandaOrderSystem.MainWindow>().Show();
		}


		protected override async void OnExit(ExitEventArgs e)
		{
			if (_host != null) await _host.StopAsync();
			_host?.Dispose();
			base.OnExit(e);
		}
	}

}
