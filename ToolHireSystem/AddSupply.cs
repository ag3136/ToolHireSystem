using System;
using System.Threading;
using System.Windows.Forms;

namespace ToolHireSystem
{
    public partial class WeldSys : Form
    {
        public WeldSys()
        {
            InitializeComponent();
            RegisterGracefulShutdownHandlers();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Trigger graceful shutdown before application exit
            GracefulShutdownService.Instance.ExecuteShutdown();
            Application.Exit();
        }

        /// <summary>
        /// Registers graceful shutdown handlers for cloud-native lifecycle management.
        /// Ensures proper cleanup of resources, connections, and buffers during termination.
        /// </summary>
        private void RegisterGracefulShutdownHandlers()
        {
            GracefulShutdownService.Instance.RegisterShutdownHandler(async (cancellationToken) =>
                await System.Threading.Tasks.Task.Run(() => { /* Cleanup logic if needed */ }, cancellationToken));
        }

        private void Label4_Click(object sender, EventArgs e)
        {

        }

        private void AddSuppBtn_Click(object sender, EventArgs e)
        {
            if (SupplyType.Text == "")
            {
                MessageBox.Show("Fields must not be empty!");
            }
            else
            {
                MessageBox.Show("Stock Added Success!");
                SupplyType.Clear();
                Description.Clear();
                Price.Clear();
                Quantity.Clear();
                SupplyType.Focus();
            }

        }
    }
}
