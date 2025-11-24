namespace DanielTSemana6;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Si sigues usando AppShell, puede quedar:
        // MainPage = new AppShell();

        // O si quieres ir directo a MainPage sin Shell:
        MainPage = new NavigationPage(new MainPage());
    }
}
