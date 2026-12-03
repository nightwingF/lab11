namespace Lab10;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		UserAppTheme = AppTheme.Light;   // same look on every phone (light theme)
	}

	/// <summary>Wraps a page in the purple navigation bar used by all pages of the lab.</summary>
	public static NavigationPage CreateNav(Page root) => new(root)
	{
		BarBackgroundColor = Color.FromArgb("#512BD4"),
		BarTextColor = Colors.White
	};

	/// <summary>Replaces the whole page stack (used after login / logout).</summary>
	public static void SetRoot(Page root)
	{
		if (Current?.Windows.FirstOrDefault() is Window w)
			w.Page = CreateNav(root);
	}

	protected override Window CreateWindow(IActivationState? activationState)
		=> new Window(CreateNav(new MainPage()));   // MainPage decides: login screen or automatic login
}
