using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MirandaDomain.Queries;
using MirandaFramework;
using System.Linq;
using System.Collections.Generic;
using MirandaDomain.Models;

namespace MirandaFramework.Queries
{
	public class GetAllOrdersQueryHandler
	{
		private readonly OrderingDbContextFactory _factory;


		public GetAllOrdersQueryHandler(OrderingDbContextFactory factory)
		{
			_factory = factory;
		}


		public IEnumerable<Order> Handle(GetAllOrdersQuery query)
		{
			using var db = _factory.CreateDbContext();
			return db.Orders.Select(o => new Order
			{
				CustomerName = o.CustomerName,
				Total = o.Total,
				Notes = o.Notes
			}).ToList();
		}
	}
}
