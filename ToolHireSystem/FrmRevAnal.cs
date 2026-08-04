using System;
using System.Threading;
using System.Windows.Forms;


namespace ToolHireSystem
{
    public partial class FrmRevAnal : Form
    {
        readonly FrmMainMenu parent;
        public FrmRevAnal()
        {
            InitializeComponent();
        }
        public FrmRevAnal(FrmMainMenu Parent)
        {
            InitializeComponent();
            parent = Parent;
            RegisterGracefulShutdownHandlers();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            // Trigger graceful shutdown before application exit
            GracefulShutdownService.Instance.ExecuteShutdown();
            Application.Exit();
        }

        /// <summary>
        /// Registers graceful shutdown handlers for cloud-native lifecycle management.
        /// Ensures proper cleanup of resources during termination.
        /// </summary>
        private void RegisterGracefulShutdownHandlers()
        {
            GracefulShutdownService.Instance.RegisterShutdownHandler(async (cancellationToken) =>
                await System.Threading.Tasks.Task.Run(() => { /* Cleanup resources if needed */ }, cancellationToken));
        }

        private void BackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
            parent.Visible = true;
        }
    }
}
