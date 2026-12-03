using Lab10.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Maui.Storage;

namespace Lab10;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	// ---- AUTOMATIC LOGIN ---------------------------------------------------------
	// If a user name was saved in Preferences by an earlier successful login, skip the login screen.
	protected override void OnAppearing()
	{
		base.OnAppearing();
		if (Preferences.ContainsKey("Name"))
			App.SetRoot(new Page1());
	}

	// ---- Login button ----------------------------------------------------------------
	private async void Button_Clicked(object? sender, EventArgs e)
	{
		var user = txt1.Text?.Trim();
		var pass = txt2.Text;
		if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
		{
			await DisplayAlert("Alert", "Please enter the username and the password", "OK");
			return;
		}

		try
		{
			await using var con = new SqlConnection(DbConfig.ConnectionString);
			await con.OpenAsync();
			await using var cmd = new SqlCommand(
				"SELECT COUNT(1) FROM usertable WHERE username = @u AND userpass = @p", con);
			cmd.Parameters.AddWithValue("@u", user);
			cmd.Parameters.AddWithValue("@p", pass);

			if (Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0)
			{
				Preferences.Set("Name", user);        // remembered -> next start logs in automatically
				App.SetRoot(new Page1());
			}
			else
			{
				await DisplayAlert("Alert", "Wrong username or password", "OK");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Database error", "Could not connect:\n" + ex.Message, "OK");
		}
	}

	// ---- Register button -----------------------------------------------------------------
	private async void Register_Clicked(object? sender, EventArgs e)
	{
		var user = txt1.Text?.Trim();
		var pass = txt2.Text;
		if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
		{
			await DisplayAlert("Alert", "Type the new username and password, then press Register", "OK");
			return;
		}

		try
		{
			await using var con = new SqlConnection(DbConfig.ConnectionString);
			await con.OpenAsync();

			await using (var check = new SqlCommand("SELECT COUNT(1) FROM usertable WHERE username = @u", con))
			{
				check.Parameters.AddWithValue("@u", user);
				if (Convert.ToInt32(await check.ExecuteScalarAsync()) > 0)
				{
					await DisplayAlert("Alert", "This username already exists", "OK");
					return;
				}
			}

			await using var ins = new SqlCommand("INSERT INTO usertable (username, userpass) VALUES (@u, @p)", con);
			ins.Parameters.AddWithValue("@u", user);
			ins.Parameters.AddWithValue("@p", pass);
			await ins.ExecuteNonQueryAsync();
			await DisplayAlert("Alert", "Account created. You can log in now.", "OK");
		}
		catch (Exception ex)
		{
			await DisplayAlert("Database error", "Could not register:\n" + ex.Message, "OK");
		}
	}
}
