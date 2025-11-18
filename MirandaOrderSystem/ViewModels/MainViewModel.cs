using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows.Input;
using MirandaDomain.Models;
using MirandaOrderSystem.Commands;
using MirandaOrderSystem.Stores;

namespace MirandaOrderSystem.ViewModels
{
	public class MainViewModel : BaseViewModel
	{
		private readonly OrderStore _store;
		public ObservableCollection<Order> Orders => _store.Orders;


		private Order? _selectedOrder;
		public Order? SelectedOrder
		{
			get => _selectedOrder;
			set 
			{ 
				_selectedOrder = value; 
				Notify();
				((RelayCommand)UpdateOrderCommand).RaiseCanExecuteChanged();
				((RelayCommand)DeleteOrderCommand).RaiseCanExecuteChanged();
			}
		}


		public ICommand RefreshCommand { get; }
		public ICommand CreateCommand { get; }
		public ICommand UpdateOrderCommand { get; }
		public ICommand DeleteOrderCommand { get; }


		public MainViewModel(OrderStore store)
		{
			_store = store;
			RefreshCommand = new RelayCommand(async _ => await _store.LoadAsync());
			CreateCommand = new RelayCommand(_ => ShowCreateDialog());
			UpdateOrderCommand = new RelayCommand(async _ => 
			{
				if (SelectedOrder != null)
				{
					await _store.UpdateAsync(SelectedOrder);
					System.Windows.MessageBox.Show("Order updated successfully!", "Success", 
						System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
				}
			}, _ => SelectedOrder != null);
			DeleteOrderCommand = new RelayCommand(async _ => 
			{
				if (SelectedOrder != null)
				{
					var result = System.Windows.MessageBox.Show(
						$"Are you sure you want to delete order for {SelectedOrder.CustomerName}?",
						"Confirm Delete",
						System.Windows.MessageBoxButton.YesNo,
						System.Windows.MessageBoxImage.Question);
					
					if (result == System.Windows.MessageBoxResult.Yes)
					{
						await _store.DeleteAsync(SelectedOrder.Id);
						SelectedOrder = null;
					}
				}
			}, _ => SelectedOrder != null);
		}

		private async void ShowCreateDialog()
		{
			var dialog = new Views.CreateOrderWindow();
			if (dialog.ShowDialog() == true && dialog.NewOrder != null)
			{
				await _store.CreateAsync(dialog.NewOrder);
			}
		}
	}
}
