namespace PogodaKrakow;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		// [DS] Ekran wyboru miasta
		Routing.RegisterRoute("wybormiasta", typeof(Views.WyborMiastaPage));
	}
}
