using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ToolHireSystem
{
    /// <summary>
    /// Provides graceful shutdown capabilities for cloud-native applications.
    /// Manages cleanup of resources, connections, and buffers during application termination.
    /// </summary>
    public class GracefulShutdownService
    {
        private static readonly Lazy<GracefulShutdownService> _instance = 
            new Lazy<GracefulShutdownService>(() => new GracefulShutdownService());
        
        private readonly List<Func<CancellationToken, Task>> _shutdownHandlers;
        private readonly CancellationTokenSource _shutdownCts;
        private bool _isShuttingDown;

        public static GracefulShutdownService Instance => _instance.Value;

        private GracefulShutdownService()
        {
            _shutdownHandlers = new List<Func<CancellationToken, Task>>();
            _shutdownCts = new CancellationTokenSource();
            _isShuttingDown = false;
        }

        /// <summary>
        /// Registers a shutdown handler to be executed during graceful shutdown.
        /// </summary>
        public void RegisterShutdownHandler(Func<CancellationToken, Task> handler)
        {
            if (handler != null)
            {
                _shutdownHandlers.Add(handler);
            }
        }

        /// <summary>
        /// Executes all registered shutdown handlers to gracefully terminate the application.
        /// Drains connections, flushes buffers, and releases cloud resources.
        /// </summary>
        public async Task ExecuteShutdownAsync(int timeoutMs = 30000)
        {
            if (_isShuttingDown)
                return;

            _isShuttingDown = true;

            try
            {
                // Set timeout for shutdown operations
                _shutdownCts.CancelAfter(timeoutMs);

                // Execute all shutdown handlers
                var shutdownTasks = new List<Task>();
                foreach (var handler in _shutdownHandlers)
                {
                    try
                    {
                        shutdownTasks.Add(handler(_shutdownCts.Token));
                    }
                    catch (Exception ex)
                    {
                        // Log error but continue with other handlers
                        System.Diagnostics.Debug.WriteLine($"Shutdown handler error: {ex.Message}");
                    }
                }

                // Wait for all handlers to complete or timeout
                await Task.WhenAll(shutdownTasks).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Timeout occurred, force shutdown
                System.Diagnostics.Debug.WriteLine("Graceful shutdown timeout - forcing termination");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during graceful shutdown: {ex.Message}");
            }
        }

        /// <summary>
        /// Synchronous version of shutdown for Windows Forms applications.
        /// </summary>
        public void ExecuteShutdown(int timeoutMs = 30000)
        {
            ExecuteShutdownAsync(timeoutMs).GetAwaiter().GetResult();
        }
    }
}
