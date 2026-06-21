using AreaRectanguloApp.Views; // 1. Importa el namespace donde está tu nueva vista

namespace AreaRectanguloApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

       
        MainPage = new MainPage();
    }
}