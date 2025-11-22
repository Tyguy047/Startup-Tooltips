using System;
using Avalonia.Controls;
using System.Net.Http;

namespace Startup_Tooltips;

public partial class MainWindow : Window
{
    private static readonly HttpClient Client = new HttpClient();

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            // https://tips.tycloud.dev is the official server for Startup Tooltips.
            // However, we encourage our users to set up their own servers with custom tips.
            // The repository that contains the code that should run server side can be found here: https://github.com/Tyguy047/Tooltip-Server
            string result = Client.GetStringAsync("https://tips.tycloud.dev").Result;
            Tooltip.Content = result;
        }

        catch
        {
            Tooltip.Content = "Error, today's tooltip could not be fetched!";
        }
    }
}