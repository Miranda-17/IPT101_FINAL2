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
	public class DeleteOrderCommandHandler
	{
		private readonly OrderingDbContextFactory _factory;


		public DeleteOrderCommandHandler(OrderingDbContextFactory factory)
		{
			_factory = factory;
		}


		public void Handle(DeleteOrderCommand command)
		{
			using var db = _factory.CreateDbContext();
			var dto = db.Orders.FirstOrDefault(o => o.Id == command.OrderId);
			if (dto == null) return;


			db.Orders.Remove(dto);
			db.SaveChanges();
		}
	}
}
