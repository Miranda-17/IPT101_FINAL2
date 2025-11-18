using System.Windows;
using MirandaDomain.Models;

namespace MirandaOrderSystem.Views
{
	public partial class CreateOrderWindow : Window
	{
		public Order? NewOrder { get; private set; }

		public CreateOrderWindow()
		{
			InitializeComponent();
		}

		private void CreateButton_Click(object sender, RoutedEventArgs e)
		{
			if (string.IsNullOrWhiteSpace(CustomerNameTextBox.Text))
			{
				MessageBox.Show("Please enter a customer name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (!decimal.TryParse(TotalTextBox.Text, out decimal total))
			{
				MessageBox.Show("Please enter a valid total amount.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			NewOrder = new Order
			{
				CustomerName = CustomerNameTextBox.Text.Trim(),
				Total = total,
				Notes = NotesTextBox.Text.Trim(),
				CreatedAt = DateTime.UtcNow
			};

			DialogResult = true;
			Close();
		}

		private void CancelButton_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = false;
			Close();
		}
	}
}
