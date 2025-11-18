using MirandaDomain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MirandaDomain.Command
{
	public class UpdateOrderCommand
	{
		public Order Order { get; }
		public UpdateOrderCommand(Order order) => Order = order;
	}
}
