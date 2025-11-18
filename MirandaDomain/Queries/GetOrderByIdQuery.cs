using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MirandaDomain.Queries
{
	public class GetOrderByIdQuery
	{
		public int Id { get; }
		public GetOrderByIdQuery(int id) => Id = id;
	}
}
