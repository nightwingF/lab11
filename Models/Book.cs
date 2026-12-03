using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab10.Models;

/// <summary>
/// The manual's Book class (Id, Title, Price, ImageUrl, quant, info) + Stock.
/// quant raises PropertyChanged so the "Quantity" label in the cart refreshes when + / - is pressed.
/// </summary>
public class Book : INotifyPropertyChanged
{
	private int _quant;

	public int Id { get; set; }
	public string Title { get; set; } = "";
	public int Price { get; set; }
	public string ImageUrl { get; set; } = "";
	public string info { get; set; } = "";
	public int Stock { get; set; }          // bookquantity in the database

	public int quant
	{
		get => _quant;
		set
		{
			if (_quant == value) return;
			_quant = value;
			OnPropertyChanged();
			OnPropertyChanged(nameof(CanDecrease));
		}
	}

	public bool CanDecrease => _quant > 0;

	public event PropertyChangedEventHandler? PropertyChanged;
	private void OnPropertyChanged([CallerMemberName] string? name = null)
		=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
