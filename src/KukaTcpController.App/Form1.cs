namespace KukaTcpController.App;
using KukaTcpController.App.Networking;

public partial class Form1 : Form
{
    private readonly KukaTcpClient _client = new();

    public Form1()
    {
        InitializeComponent();

        _client.ConnectionChanged += Client_ConnectionChanged;
        _client.DataReceived += Client_DataReceived;
        _client.ErrorOccurred += Client_ErrorOccurred;
    }

    private async void btnConnect_Click(object? sender, EventArgs e)
    {
        string ipAddress = txtIpAddress.Text.Trim();
        int port = (int)numPort.Value;

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            MessageBox.Show(this, "Please enter a valid IP address.", "Invalid IP Address",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnConnect.Enabled = false;
        try
        {
            AppendLog($"Connecting to {ipAddress}:{port}...");
            await _client.ConnectAsync(ipAddress, port);
            AppendLog("Connected.");
        }
        catch (Exception ex)
        {
            AppendLog($"Connection failed: {ex.Message}");
            MessageBox.Show(this, ex.Message, "Connection Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            btnConnect.Enabled = true;
        }
    }

    private void btnDisconnect_Click(object? sender, EventArgs e)
    {
        _client.Disconnect();
        AppendLog("Disconnected.");
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        string command = txtCommand.Text;
        if (string.IsNullOrWhiteSpace(command))
            return;

        try
        {
            await _client.SendCommandAsync(command);
            AppendLog($"> {command}");
            txtCommand.Clear();
        }
        catch (Exception ex)
        {
            AppendLog($"Send failed: {ex.Message}");
        }
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _client.Dispose();
    }

    private void Client_ConnectionChanged(object? sender, bool isConnected)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => Client_ConnectionChanged(sender, isConnected));
            return;
        }

        lblStatus.Text = isConnected ? "Status: Connected" : "Status: Disconnected";
        btnConnect.Enabled = !isConnected;
        btnDisconnect.Enabled = isConnected;
        txtIpAddress.Enabled = !isConnected;
        numPort.Enabled = !isConnected;
    }

    private void Client_DataReceived(object? sender, string line)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => Client_DataReceived(sender, line));
            return;
        }

        AppendLog($"< {line}");
    }

    private void Client_ErrorOccurred(object? sender, string message)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => Client_ErrorOccurred(sender, message));
            return;
        }

        AppendLog($"Error: {message}");
    }

    private void AppendLog(string message)
    {
        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }
}
