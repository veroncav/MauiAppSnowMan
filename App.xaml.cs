namespace MauiAppSnowMan
{
    public class App : Application
    {
        public App()
        {
            // Если тебе не нужен App.xaml — не вызываем InitializeComponent.
            // Можно здесь выполнить какую-то инициализацию, если нужно.
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Запускаем приложение сразу со страницы SnowmanPage
            return new Window(new SnowmanPage());
        }
    }
}
