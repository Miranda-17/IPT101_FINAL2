using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MirandaFramework.DTOs
{
	[Table("Orders")]
	public class OrderDto
	{
		[Key]
		public int Id { get; set; }
		public string CustomerName { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public decimal Total { get; set; }
		public string Notes { get; set; } = string.Empty;
	}
}
