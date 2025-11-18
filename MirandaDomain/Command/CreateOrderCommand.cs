using MirandaDomain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MirandaDomain.Command
{
	
	
		public class CreateOrderCommand
		{
			public Order Order { get; }
			public CreateOrderCommand(Order order) => Order = order;
		}
	
}
