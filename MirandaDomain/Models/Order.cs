using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MirandaDomain.Models
{
	public class Order
	{
		public int Id { get; set; }
		public string CustomerName { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public decimal Total { get; set; }
		public string Notes { get; set; } = string.Empty;
	}
}
