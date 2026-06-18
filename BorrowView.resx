using App.WinForms.Forms;

// Program.cs — application entry point (same pattern as lectures)
// [STAThread] is required for WinForms (Single-Threaded Apartment for COM interop)

namespace App.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();      // .NET 6+ equivalent of EnableVisualStyles
            Application.Run(new MainForm());
        }
    }
}
