using Lab10.Data;
using Lab10.Models;
using Microsoft.Data.SqlClient;

namespace Lab10;

public partial class Page1 : ContentPage
{
	private readonly List<BookCata> BookC = new();

	public Page1()
	{
		InitializeComponent();

		BookC.Add(new BookCata { cataTitle = "Science Books",     ImageUrl = "b1.jpg", cata = 1 });
		BookC.Add(new BookCata { cataTitle = "Programming Books", ImageUrl = "b2.jpg", cata = 2 });
		BookC.Add(new BookCata { cataTitle = "Math Books",        ImageUrl = "b3.jpg", cata = 3 });
		BookC.Add(new BookCata { cataTitle = "IT Books",          ImageUrl = "b4.jpg", cata = 4 });
		BookC.Add(new BookCata { cataTitle = "General Books",     ImageUrl = "b5.jpg", cata = 5 });
		BookC.Add(new BookCata { cataTitle = "Data Books",        ImageUrl = "b6.jpg", cata = 6 });
		collView.ItemsSource = BookC;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (collView.SelectedItem is BookCata current)
			await LoadBooksAsync(current);          // coming back from the cart: refresh stock
		else
			collView.SelectedItem = BookC[0];       // first time: select the first category
	}

	private async void OnCollectionViewSelectionChanged(object? sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection.FirstOrDefault() is BookCata current)
			await LoadBooksAsync(current);
	}

	private async Task LoadBooksAsync(BookCata current)
	{
		var books = new List<Book>();
		try
		{
			await using var con = new SqlConnection(DbConfig.ConnectionString);
			await con.OpenAsync();
			const string sql = "SELECT Id, title, description, price, bookquantity, image FROM book WHERE cata = @cata";
			await using var cmd = new SqlCommand(sql, con);
			cmd.Parameters.AddWithValue("@cata", current.cata);
			await using var reader = await cmd.ExecuteReaderAsync();
			while (await reader.ReadAsync())
			{
				books.Add(new Book
				{
					Id = reader.GetInt32(0),
					Title = reader.IsDBNull(1) ? "" : reader.GetString(1),
					info = reader.IsDBNull(2) ? "" : reader.GetString(2),
					Price = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
					Stock = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
					ImageUrl = reader.IsDBNull(5) ? "" : reader.GetString(5)
				});
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Database error", "Could not load books:\n" + ex.Message, "OK");
		}

		myListView.ItemsSource = books;
	}

	// tapping a book opens the cart (Page2) with that book added
	private async void myListView_ItemSelected(object? sender, SelectedItemChangedEventArgs e)
	{
		if (e.SelectedItem is not Book selectedBook)
			return;
		myListView.SelectedItem = null;             // allows tapping the same book again

		if (selectedBook.Stock <= 0)
		{
			await DisplayAlert("Sorry", selectedBook.Title + " is out of stock.", "OK");
			return;
		}

		selectedBook.quant = 1;
		await Navigation.PushAsync(new Page2(selectedBook));
	}
}
