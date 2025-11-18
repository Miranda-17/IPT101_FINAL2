using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MirandaDomain.Command;
using MirandaFramework;
using System.Linq;

namespace MirandaFramework.Commands
{
	public class UpdateOrderCommandHandler
	{
		private readonly OrderingDbContextFactory _factory;


		public UpdateOrderCommandHandler(OrderingDbContextFactory factory)
		{
			_factory = factory;
		}


		public void Handle(UpdateOrderCommand command)
		{
			using var db = _factory.CreateDbContext();
			var dto = db.Orders.FirstOrDefault(o => o.Id == command.Order.Id);
			if (dto == null) return;


			dto.CustomerName = command.Order.CustomerName;
			dto.Total = command.Order.Total;
			dto.Notes = command.Order.Notes;


			db.SaveChanges();
		}
	}
}
