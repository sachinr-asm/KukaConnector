using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KukaTcpController.App.Networking
{
    /// <summary>
    /// Simple TCP client used to send commands to and receive responses from
    /// a KUKA KR C4 controller (e.g. KR 4 R600-3) running a TCP server
    /// (such as a KUKA.EthernetKRL XML server or a custom socket server
    /// implemented in the robot's KRL program).
    /// </summary>
    public sealed class KukaTcpClient : IDisposable
    {
        private TcpClient? _tcpClient;
        private NetworkStream? _stream;
        private CancellationTokenSource? _listenCts;

        /// <summary>Raised whenever a line of data is received from the robot.</summary>
        public event EventHandler<string>? DataReceived;

        /// <summary>Raised when the connection state changes.</summary>
        public event EventHandler<bool>? ConnectionChanged;

        /// <summary>Raised when an error occurs on the connection or during send/receive.</summary>
        public event EventHandler<string>? ErrorOccurred;

        public bool IsConnected => _tcpClient?.Connected ?? false;

        /// <summary>
        /// Connects to the robot controller.
        /// </summary>
        /// <param name="ipAddress">IP address of the KUKA KR C4 controller.</param>
        /// <param name="port">TCP port the robot's server is listening on (commonly 54600 for EthernetKRL, or a custom port).</param>
        /// <param name="timeoutMs">Connection timeout in milliseconds.</param>
        public async Task ConnectAsync(string ipAddress, int port, int timeoutMs = 5000)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                throw new ArgumentException("IP address must be provided.", nameof(ipAddress));

            Disconnect();

            _tcpClient = new TcpClient();

            using var cts = new CancellationTokenSource(timeoutMs);
            var connectTask = _tcpClient.ConnectAsync(ipAddress, port);
            var completed = await Task.WhenAny(connectTask, Task.Delay(timeoutMs, cts.Token));

            if (completed != connectTask || !_tcpClient.Connected)
            {
                _tcpClient.Dispose();
                _tcpClient = null;
                throw new TimeoutException($"Unable to connect to {ipAddress}:{port} within {timeoutMs} ms.");
            }

            _stream = _tcpClient.GetStream();
            ConnectionChanged?.Invoke(this, true);

            _listenCts = new CancellationTokenSource();
            _ = Task.Run(() => ListenLoopAsync(_listenCts.Token));
        }

        /// <summary>
        /// Sends a command string to the robot. A newline terminator is appended
        /// since most KRL socket servers expect line-delimited messages.
        /// </summary>
        public async Task SendCommandAsync(string command)
        {
            if (_stream == null || !IsConnected)
                throw new InvalidOperationException("Not connected to the robot controller.");

            if (!command.EndsWith("\n"))
                command += "\n";

            var buffer = Encoding.ASCII.GetBytes(command);
            await _stream.WriteAsync(buffer, 0, buffer.Length);
            await _stream.FlushAsync();
        }

        private async Task ListenLoopAsync(CancellationToken token)
        {
            var buffer = new byte[4096];
            var textBuffer = new StringBuilder();

            try
            {
                while (!token.IsCancellationRequested && _stream != null)
                {
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (bytesRead == 0)
                    {
                        // Remote end closed the connection.
                        break;
                    }

                    textBuffer.Append(Encoding.ASCII.GetString(buffer, 0, bytesRead));

                    string chunk = textBuffer.ToString();
                    int newlineIndex;
                    while ((newlineIndex = chunk.IndexOf('\n')) >= 0)
                    {
                        string line = chunk.Substring(0, newlineIndex).TrimEnd('\r');
                            if (line.Length > 0)
                            {
                                string decodedLine = TryFromHex(line, out string decoded) ? decoded : line;
                                DataReceived?.Invoke(this, decodedLine);
                            }

                            chunk = chunk.Substring(newlineIndex + 1);
                    }

                    textBuffer.Clear();
                    textBuffer.Append(chunk);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when disconnecting.
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex.Message);
            }
            finally
            {
                ConnectionChanged?.Invoke(this, false);
            }
        }

        public void Disconnect()
        {
            try
            {
                _listenCts?.Cancel();
                _stream?.Close();
                _tcpClient?.Close();
            }
            catch
            {
                // Ignore errors during teardown.
            }
            finally
            {
                _stream = null;
                _tcpClient = null;
                _listenCts?.Dispose();
                _listenCts = null;
            }
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
