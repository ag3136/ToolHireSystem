using System;
using System.Windows.Forms;

namespace ToolHireSystem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Initialize graceful shutdown service for cloud-native lifecycle management
            var shutdownService = GracefulShutdownService.Instance;
            
            // Register application exit handler for graceful shutdown
            Application.ApplicationExit += (sender, e) =>
            {
                shutdownService.ExecuteShutdown();
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmMainMenu());
        }
    }
}
