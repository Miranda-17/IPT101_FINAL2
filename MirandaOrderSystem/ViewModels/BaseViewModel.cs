using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MirandaOrderSystem.ViewModels
{
	public class BaseViewModel : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged;
		protected void Notify([CallerMemberName] string? prop = null)
		=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}
}
