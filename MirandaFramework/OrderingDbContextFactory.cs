using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;


namespace MirandaFramework
{
	public class OrderingDbContextFactory
	{
		public OrderingDbContext CreateDbContext()
		{
			IConfiguration config = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.json", optional: false)
			.Build();


			var optionsBuilder = new DbContextOptionsBuilder<OrderingDbContext>();
			optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"),
				sqlOptions => sqlOptions.EnableRetryOnFailure());


			return new OrderingDbContext(optionsBuilder.Options);
		}
	}
}