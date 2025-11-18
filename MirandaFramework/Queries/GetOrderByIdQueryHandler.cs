using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MirandaDomain.Queries;
using MirandaFramework;
using MirandaDomain.Models;
using System.Linq;

namespace MirandaFramework.Queries
{
	public class GetOrderByIdQueryHandler
	{
		private readonly OrderingDbContextFactory _factory;


		public GetOrderByIdQueryHandler(OrderingDbContextFactory factory)
		{
			_factory = factory;
		}


		public Order? Handle(GetOrderByIdQuery query)
		{
			using var db = _factory.CreateDbContext();
			var dto = db.Orders.FirstOrDefault(o => o.Id == query.Id);
			if (dto == null) return null;


			return new Order
			{
				Id = dto.Id,
				CustomerName = dto.CustomerName,
				CreatedAt = dto.CreatedAt,
				Total = dto.Total,
				Notes = dto.Notes
			};
		}
	}
}
