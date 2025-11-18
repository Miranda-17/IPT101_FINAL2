using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using MirandaDomain.Models;
using MirandaOrderSystem.Commands;
using MirandaOrderSystem.Stores;

namespace MirandaOrderSystem.ViewModels
{
	public class OrderViewModel : BaseViewModel
	{
		private readonly OrderStore _store;
		public Order Model { get; }

		public ICommand SaveCommand { get; }
		public ICommand DeleteCommand { get; }

		public OrderViewModel(Order order, OrderStore store)
		{
			Model = order;
			_store = store;
			SaveCommand = new RelayCommand(async _ => await _store.UpdateAsync(Model));
			DeleteCommand = new RelayCommand(async _ => await _store.DeleteAsync(Model.Id));
		}
	}
}
