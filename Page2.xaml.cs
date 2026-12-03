using System.Collections.ObjectModel;
using Lab10.Data;
using Lab10.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Maui.Storage;

namespace Lab10;

public partial class Page2 : ContentPage
{
	// the cart is static so it survives while the user goes back to Page1 and picks more books
	public static ObservableCollection<Book> BuyBooks = new();

	public Page2(Book bk)
	{
		InitializeComponent();

		var existing = BuyBooks.FirstOrDefault(b => b.Id == bk.Id);
		if (existing == null)
			BuyBooks.Add(bk);                        // new book in the cart (quant = 1)
		else if (existing.quant < existing.Stock)
			existing.quant++;                        // same book again -> one more copy

		myListView.ItemsSource = BuyBooks;
	}

	// ---- quantity buttons ------------------------------------------------------------
	private async void OnPlusClicked(object? sender, EventArgs e)
	{
		if (sender is not Button { BindingContext: Book book })
			return;

		if (book.quant < book.Stock)
			book.quant++;
		else
			await DisplayAlert("Stock", "Only " + book.Stock + " copies of \"" + book.Title + "\" are available.", "OK");
	}

	private void OnMinusClicked(object? sender, EventArgs e)
	{
		if (sender is Button { BindingContext: Book book } && book.quant > 0)
			book.quant--;
	}

	// ---- Continue shopping ------------------------------------------------------------
	private async void Button_Clicked(object? sender, EventArgs e)
	{
		await Navigation.PopAsync();                 // back to Page1 (the cart is kept)
	}

	// ---- BUY : bookorder + orderline rows, stock update ------------------------------------
	private async void Button_Clicked_1(object? sender, EventArgs e)
	{
		var items = BuyBooks.Where(b => b.quant > 0).ToList();   // quantity 0 = not bought
		if (items.Count == 0)
		{
			await DisplayAlert("Alert", "Your cart is empty. Choose a book and a quantity first.", "OK");
			return;
		}

		string custname = Preferences.Get("Name", "Guest");     // login saved in Preferences
		int tot = 0;

		try
		{
			await using var con = new SqlConnection(DbConfig.ConnectionString);
			await con.OpenAsync();
			await using var tx = con.BeginTransaction();

			// 1) order header (total = 0 for now) - OUTPUT gives us the new order id
			int idd;
			await using (var cmd = new SqlCommand(
				"INSERT INTO bookorder (custname, orderdate, total) OUTPUT INSERTED.Id VALUES (@n, @d, 0)", con, tx))
			{
				cmd.Parameters.AddWithValue("@n", custname);
				cmd.Parameters.AddWithValue("@d", DateTime.Today);
				idd = Convert.ToInt32(await cmd.ExecuteScalarAsync());
			}

			// 2) one orderline per book + reduce the stock
			foreach (var book in items)
			{
				await using (var upd = new SqlCommand(
					"UPDATE book SET bookquantity = bookquantity - @q WHERE Id = @id AND bookquantity >= @q", con, tx))
				{
					upd.Parameters.AddWithValue("@q", book.quant);
					upd.Parameters.AddWithValue("@id", book.Id);
					if (await upd.ExecuteNonQueryAsync() == 0)
					{
						tx.Rollback();               // nothing is saved if one book has not enough stock
						await DisplayAlert("Stock", "Not enough stock for \"" + book.Title + "\". Nothing was saved.", "OK");
						return;
					}
				}

				await using (var line = new SqlCommand(
					"INSERT INTO orderline (orderid, itemname, itemquant, itemprice) VALUES (@o, @t, @q, @p)", con, tx))
				{
					line.Parameters.AddWithValue("@o", idd);
					line.Parameters.AddWithValue("@t", book.Title);
					line.Parameters.AddWithValue("@q", book.quant);
					line.Parameters.AddWithValue("@p", book.Price);
					await line.ExecuteNonQueryAsync();
				}

				tot += book.quant * book.Price;
			}

			// 3) real total
			await using (var done = new SqlCommand("UPDATE bookorder SET total = @t WHERE Id = @id", con, tx))
			{
				done.Parameters.AddWithValue("@t", tot);
				done.Parameters.AddWithValue("@id", idd);
				await done.ExecuteNonQueryAsync();
			}

			tx.Commit();
		}
		catch (Exception ex)
		{
			await DisplayAlert("Database error", "Could not save the order:\n" + ex.Message, "OK");
			return;
		}

		await DisplayAlert("Alert", "Thank You for your purchase you need to pay " + tot, "OK");

		BuyBooks.Clear();                            // empty the cart
		await Navigation.PopAsync();                 // back to Page1
	}

	// ---- Home image button : log out -----------------------------------------------------------
	private void ImageButton_Clicked(object? sender, EventArgs e)
	{
		if (Preferences.ContainsKey("Name"))
		{
			Preferences.Remove("Pass");
			Preferences.Remove("Name");
		}
		BuyBooks.Clear();
		App.SetRoot(new MainPage());                 // login page
	}
}
