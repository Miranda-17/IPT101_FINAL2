using MirandaDomain.Models;
using MirandaFramework.Commands;
using MirandaFramework.Queries;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;

namespace MirandaOrderSystem.Stores
{
	public class OrderStore
	{
		private readonly GetAllOrdersQueryHandler _getAll;
		private readonly CreateOrderCommandHandler _create;
		private readonly UpdateOrderCommandHandler _update;
		private readonly DeleteOrderCommandHandler _delete;


		public ObservableCollection<Order> Orders { get; } = new();


		public OrderStore(GetAllOrdersQueryHandler getAll, CreateOrderCommandHandler create, UpdateOrderCommandHandler update, DeleteOrderCommandHandler delete)
		{
			_getAll = getAll;
			_create = create;
			_update = update;
			_delete = delete;
		}


		public Task LoadAsync()
		{
			Orders.Clear();
			foreach (var order in _getAll.Handle(new MirandaDomain.Queries.GetAllOrdersQuery()))
				Orders.Add(order);
			return Task.CompletedTask;
		}


		public async Task CreateAsync(Order order)
		{
			try
			{
				var newId = _create.Handle(new MirandaDomain.Command.CreateOrderCommand(order));
				order.Id = newId;
				Orders.Add(order);
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show($"Error creating order: {ex.Message}\n\n{ex.InnerException?.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
			}
		}


		public Task UpdateAsync(Order order)
		{
			_update.Handle(new MirandaDomain.Command.UpdateOrderCommand(order));
			return Task.CompletedTask;
		}


		public Task DeleteAsync(int id)
		{
			_delete.Handle(new MirandaDomain.Command.DeleteOrderCommand(id));
			var found = System.Linq.Enumerable.FirstOrDefault(Orders, o => o.Id == id);
			if (found != null) Orders.Remove(found);
			return Task.CompletedTask;
		}
	}
}
