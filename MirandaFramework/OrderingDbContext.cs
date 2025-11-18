using Microsoft.EntityFrameworkCore;
using MirandaFramework.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace MirandaFramework
{
	public class OrderingDbContext : DbContext
	{
		public DbSet<OrderDto> Orders { get; set; }


		public OrderingDbContext(DbContextOptions<OrderingDbContext> options)
		: base(options)
		{
		}


		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<OrderDto>().ToTable("Orders");
		}
	}
	}
