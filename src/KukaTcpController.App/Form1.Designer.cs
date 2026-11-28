namespace KukaTcpController.App;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblIpAddress;
    private System.Windows.Forms.TextBox txtIpAddress;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.TextBox txtLog;
    private System.Windows.Forms.TextBox txtCommand;
    private System.Windows.Forms.Button btnSend;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.lblIpAddress = new System.Windows.Forms.Label();
        this.txtIpAddress = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.numPort = new System.Windows.Forms.NumericUpDown();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.lblStatus = new System.Windows.Forms.Label();
        this.txtLog = new System.Windows.Forms.TextBox();
        this.txtCommand = new System.Windows.Forms.TextBox();
        this.btnSend = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        this.SuspendLayout();
        //
        // lblIpAddress
        //
        this.lblIpAddress.AutoSize = true;
        this.lblIpAddress.Location = new System.Drawing.Point(12, 15);
        this.lblIpAddress.Name = "lblIpAddress";
        this.lblIpAddress.Size = new System.Drawing.Size(60, 15);
        this.lblIpAddress.Text = "IP Address:";
        //
        // txtIpAddress
        //
        this.txtIpAddress.Location = new System.Drawing.Point(90, 12);
        this.txtIpAddress.Name = "txtIpAddress";
        this.txtIpAddress.Size = new System.Drawing.Size(140, 23);
        this.txtIpAddress.Text = "192.168.1.1";
        //
        // lblPort
        //
        this.lblPort.AutoSize = true;
        this.lblPort.Location = new System.Drawing.Point(245, 15);
        this.lblPort.Name = "lblPort";
        this.lblPort.Size = new System.Drawing.Size(32, 15);
        this.lblPort.Text = "Port:";
        //
        // numPort
        //
        this.numPort.Location = new System.Drawing.Point(283, 12);
        this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numPort.Name = "numPort";
        this.numPort.Size = new System.Drawing.Size(80, 23);
        this.numPort.Value = new decimal(new int[] { 54600, 0, 0, 0 });
        //
        // btnConnect
        //
        this.btnConnect.Location = new System.Drawing.Point(380, 11);
        this.btnConnect.Name = "btnConnect";
        this.btnConnect.Size = new System.Drawing.Size(90, 25);
        this.btnConnect.Text = "Connect";
        this.btnConnect.UseVisualStyleBackColor = true;
        this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
        //
        // btnDisconnect
        //
        this.btnDisconnect.Enabled = false;
        this.btnDisconnect.Location = new System.Drawing.Point(476, 11);
        this.btnDisconnect.Name = "btnDisconnect";
        this.btnDisconnect.Size = new System.Drawing.Size(90, 25);
        this.btnDisconnect.Text = "Disconnect";
        this.btnDisconnect.UseVisualStyleBackColor = true;
        this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
        //
        // lblStatus
        //
        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new System.Drawing.Point(12, 46);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(97, 15);
        this.lblStatus.Text = "Status: Disconnected";
        //
        // txtLog
        //
        this.txtLog.Location = new System.Drawing.Point(12, 70);
        this.txtLog.Multiline = true;
        this.txtLog.Name = "txtLog";
        this.txtLog.ReadOnly = true;
        this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtLog.Size = new System.Drawing.Size(554, 300);
        //
        // txtCommand
        //
        this.txtCommand.Location = new System.Drawing.Point(12, 384);
        this.txtCommand.Name = "txtCommand";
        this.txtCommand.Size = new System.Drawing.Size(460, 23);
        //
        // btnSend
        //
        this.btnSend.Location = new System.Drawing.Point(478, 383);
        this.btnSend.Name = "btnSend";
        this.btnSend.Size = new System.Drawing.Size(88, 25);
        this.btnSend.Text = "Send";
        this.btnSend.UseVisualStyleBackColor = true;
        this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
        //
        // Form1
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(580, 420);
        this.Controls.Add(this.lblIpAddress);
        this.Controls.Add(this.txtIpAddress);
        this.Controls.Add(this.lblPort);
        this.Controls.Add(this.numPort);
        this.Controls.Add(this.btnConnect);
        this.Controls.Add(this.btnDisconnect);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.txtLog);
        this.Controls.Add(this.txtCommand);
        this.Controls.Add(this.btnSend);
        this.Name = "Form1";
        this.Text = "KUKA TCP Controller";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
