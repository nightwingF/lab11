namespace Lab10.Data;

/// <summary>
/// *** EDIT THE CONNECTION STRING BELOW BEFORE RUNNING ***
///  A) Local SQL Server / SQL Express, app running in the Android emulator:
///       Data Source=10.0.2.2,1433;   (10.0.2.2 = "localhost" of your PC as seen from the emulator)
///  B) Hosted server (site4now / MyWindowsHosting ...): use the values from your hosting panel.
/// SQL authentication (User ID + Password) is required - Windows authentication does not work from Android.
/// </summary>
public static class DbConfig
{
	public const string ConnectionString =
        "Data Source=10.0.2.2,59469;Initial Catalog=Lab10DB;User ID=sa;Password=Lab10Pass1;" +
		"Persist Security Info=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=15";
}
