using MirandaDomain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MirandaDomain.Command
{
	public class DeleteOrderCommand
	{
		public int OrderId { get; }
		public DeleteOrderCommand(int orderId) => OrderId = orderId;
	}
}
