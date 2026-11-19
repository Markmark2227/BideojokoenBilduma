using Microsoft.UI.Xaml;

namespace BideojokoenBilduma.WinUI
{
    /// <summary>
    /// Windows-eko (WinUI) aplikazio-klasea. Windows-en exekutatzen den lehen kodea da,
    /// eta MAUI aplikazioa sortzeko MauiProgram klaseari deitzen dio.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Eraikitzailea: Windows-eko aplikazio-objektua hasieratzen du (main() funtzioaren baliokidea).
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// MAUI aplikazioa sortzen du konfigurazio partekatua erabiliz.
        /// </summary>
        /// <returns>MauiProgram-ek eraikitako MAUI aplikazioa.</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
