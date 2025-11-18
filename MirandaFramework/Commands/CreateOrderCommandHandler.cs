using MirandaDomain.Command;
using MirandaFramework;
using MirandaFramework.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MirandaFramework.Commands
{
	public class CreateOrderCommandHandler
	{
		private readonly OrderingDbContextFactory _factory;


		public CreateOrderCommandHandler(OrderingDbContextFactory factory)
		{
			_factory = factory;
		}


		public int Handle(CreateOrderCommand command)
		{
			using var db = _factory.CreateDbContext();
			var dto = new OrderDto
			{
				CustomerName = command.Order.CustomerName,
				CreatedAt = command.Order.CreatedAt,
				Total = command.Order.Total,
				Notes = command.Order.Notes
			};


			db.Orders.Add(dto);
			db.SaveChanges();
			
			return dto.Id;
		}
	}
}
