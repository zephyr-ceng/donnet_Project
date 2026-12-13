namespace WinForms_SerialPort;

partial class Form1
{
    /// <summary>
    ///  必需的设计器变量。
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  清理正在使用的资源。
    /// </summary>
    /// <param name="disposing">如果应释放托管资源，则为 true；否则为 false。</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows 窗体设计器生成的代码

    /// <summary>
    /// 设计器支持所需的方法——不要使用代码编辑器
    /// 修改此方法的内容。
    /// </summary>
    private void InitializeComponent()
    {
        lblinput = new Label();
        txtinput = new TextBox();
        btnSend = new Button();
        richTextBox = new RichTextBox();
        label1 = new Label();
        brtnClear = new Button();
        btnOpen = new Button();
        lblStatus = new Label();
        comPort = new Label();
        BaudRate = new Label();
        cmbPort = new ComboBox();
        cmbBaudRate = new ComboBox();
        cmbSendMode = new ComboBox();
        cmbReceiveMode = new ComboBox();
        lblTxBytes = new Label();
        lblRxBytes = new Label();
        lblTxFrames = new Label();
        lblRxFrames = new Label();
        btnResetStatistics = new Button();
        groupBoxStatistics = new GroupBox();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        groupBoxStatistics.SuspendLayout();
        SuspendLayout();
        // 
        // lblinput
        // 
        lblinput.Anchor = AnchorStyles.None;
        lblinput.AutoSize = true;
        lblinput.Location = new Point(12, 9);
        lblinput.Name = "lblinput";
        lblinput.Size = new Size(56, 17);
        lblinput.TabIndex = 0;
        lblinput.Text = "输入数据";
        // 
        // txtinput
        // 
        txtinput.BorderStyle = BorderStyle.FixedSingle;
        txtinput.Location = new Point(12, 29);
        txtinput.Multiline = true;
        txtinput.Name = "txtinput";
        txtinput.Size = new Size(462, 120);
        txtinput.TabIndex = 1;
        // 
        // btnSend
        // 
        btnSend.Location = new Point(74, 6);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(75, 23);
        btnSend.TabIndex = 2;
        btnSend.Text = "显示数据";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += btnSend_Click;
        // 
        // richTextBox
        // 
        richTextBox.BorderStyle = BorderStyle.FixedSingle;
        richTextBox.Location = new Point(486, 29);
        richTextBox.Name = "richTextBox";
        richTextBox.ScrollBars = RichTextBoxScrollBars.None;
        richTextBox.Size = new Size(486, 120);
        richTextBox.TabIndex = 3;
        richTextBox.Text = "";
        // 
        // label1
        // 
        label1.Anchor = AnchorStyles.None;
        label1.AutoSize = true;
        label1.Location = new Point(486, 6);
        label1.Name = "label1";
        label1.Size = new Size(56, 17);
        label1.TabIndex = 4;
        label1.Text = "接收数据";
        // 
        // brtnClear
        // 
        brtnClear.Location = new Point(548, 3);
        brtnClear.Name = "brtnClear";
        brtnClear.Size = new Size(75, 23);
        brtnClear.TabIndex = 5;
        brtnClear.Text = "清除接收";
        brtnClear.UseVisualStyleBackColor = true;
        brtnClear.Click += btnClear_Click;
        // 
        // btnOpen
        // 
        btnOpen.Location = new Point(228, 172);
        btnOpen.Name = "btnOpen";
        btnOpen.Size = new Size(75, 23);
        btnOpen.TabIndex = 10;
        btnOpen.Text = "打开串口";
        btnOpen.UseVisualStyleBackColor = true;
        btnOpen.Click += btnOpen_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(363, 172);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(44, 17);
        lblStatus.TabIndex = 11;
        lblStatus.Text = "未连接";
        // 
        // comPort
        // 
        comPort.AutoSize = true;
        comPort.Location = new Point(23, 182);
        comPort.Name = "comPort";
        comPort.Size = new Size(44, 17);
        comPort.TabIndex = 12;
        comPort.Text = "端口：";
        // 
        // BaudRate
        // 
        BaudRate.AutoSize = true;
        BaudRate.Location = new Point(23, 239);
        BaudRate.Name = "BaudRate";
        BaudRate.Size = new Size(56, 17);
        BaudRate.TabIndex = 13;
        BaudRate.Text = "波特率：";
        // 
        // cmbPort
        // 
        cmbPort.FormattingEnabled = true;
        cmbPort.Location = new Point(87, 175);
        cmbPort.Name = "cmbPort";
        cmbPort.Size = new Size(121, 25);
        cmbPort.TabIndex = 14;
        // 
        // cmbBaudRate
        // 
        cmbBaudRate.FormattingEnabled = true;
        cmbBaudRate.Items.AddRange(new object[] { "9600", "", "19200", "", "38400", "", "57600", "", "115200" });
        cmbBaudRate.Location = new Point(85, 239);
        cmbBaudRate.Name = "cmbBaudRate";
        cmbBaudRate.Size = new Size(121, 25);
        cmbBaudRate.TabIndex = 15;
        // 
        // cmbSendMode
        // 
        cmbSendMode.FormattingEnabled = true;
        cmbSendMode.Location = new Point(155, 3);
        cmbSendMode.Name = "cmbSendMode";
        cmbSendMode.Size = new Size(67, 25);
        cmbSendMode.TabIndex = 16;
        // 
        // cmbReceiveMode
        // 
        cmbReceiveMode.FormattingEnabled = true;
        cmbReceiveMode.Location = new Point(629, 3);
        cmbReceiveMode.Name = "cmbReceiveMode";
        cmbReceiveMode.Size = new Size(68, 25);
        cmbReceiveMode.TabIndex = 17;
        // 
        // lblTxBytes
        // 
        lblTxBytes.AutoSize = true;
        lblTxBytes.Location = new Point(88, 35);
        lblTxBytes.Name = "lblTxBytes";
        lblTxBytes.Size = new Size(13, 17);
        lblTxBytes.TabIndex = 18;
        lblTxBytes.Text = "_";
        // 
        // lblRxBytes
        // 
        lblRxBytes.AutoSize = true;
        lblRxBytes.Location = new Point(298, 35);
        lblRxBytes.Name = "lblRxBytes";
        lblRxBytes.Size = new Size(13, 17);
        lblRxBytes.TabIndex = 19;
        lblRxBytes.Text = "_";
        // 
        // lblTxFrames
        // 
        lblTxFrames.AutoSize = true;
        lblTxFrames.Location = new Point(88, 73);
        lblTxFrames.Name = "lblTxFrames";
        lblTxFrames.Size = new Size(13, 17);
        lblTxFrames.TabIndex = 20;
        lblTxFrames.Text = "_";
        // 
        // lblRxFrames
        // 
        lblRxFrames.AutoSize = true;
        lblRxFrames.Location = new Point(298, 73);
        lblRxFrames.Name = "lblRxFrames";
        lblRxFrames.Size = new Size(13, 17);
        lblRxFrames.TabIndex = 21;
        lblRxFrames.Text = "_";
        // 
        // btnResetStatistics
        // 
        btnResetStatistics.Location = new Point(332, 236);
        btnResetStatistics.Name = "btnResetStatistics";
        btnResetStatistics.Size = new Size(75, 23);
        btnResetStatistics.TabIndex = 22;
        btnResetStatistics.Text = "清零统计";
        btnResetStatistics.UseVisualStyleBackColor = true;
        btnResetStatistics.Click += btnResetStatistics_Click;
        // 
        // groupBoxStatistics
        // 
        groupBoxStatistics.Controls.Add(label4);
        groupBoxStatistics.Controls.Add(label5);
        groupBoxStatistics.Controls.Add(lblTxBytes);
        groupBoxStatistics.Controls.Add(lblTxFrames);
        groupBoxStatistics.Controls.Add(label3);
        groupBoxStatistics.Controls.Add(lblRxFrames);
        groupBoxStatistics.Controls.Add(label2);
        groupBoxStatistics.Controls.Add(lblRxBytes);
        groupBoxStatistics.Location = new Point(486, 172);
        groupBoxStatistics.Name = "groupBoxStatistics";
        groupBoxStatistics.Size = new Size(486, 106);
        groupBoxStatistics.TabIndex = 23;
        groupBoxStatistics.TabStop = false;
        groupBoxStatistics.Text = "串口通信统计";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(9, 35);
        label2.Name = "label2";
        label2.Size = new Size(80, 17);
        label2.TabIndex = 24;
        label2.Text = "发送字节数：";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(200, 35);
        label3.Name = "label3";
        label3.Size = new Size(80, 17);
        label3.TabIndex = 25;
        label3.Text = "接收字节数：";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(9, 73);
        label4.Name = "label4";
        label4.Size = new Size(68, 17);
        label4.TabIndex = 26;
        label4.Text = "发送帧数：";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(200, 73);
        label5.Name = "label5";
        label5.Size = new Size(68, 17);
        label5.TabIndex = 27;
        label5.Text = "接收帧数：";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 661);
        Controls.Add(groupBoxStatistics);
        Controls.Add(btnResetStatistics);
        Controls.Add(cmbReceiveMode);
        Controls.Add(cmbSendMode);
        Controls.Add(cmbBaudRate);
        Controls.Add(cmbPort);
        Controls.Add(BaudRate);
        Controls.Add(comPort);
        Controls.Add(lblStatus);
        Controls.Add(btnOpen);
        Controls.Add(brtnClear);
        Controls.Add(label1);
        Controls.Add(richTextBox);
        Controls.Add(btnSend);
        Controls.Add(txtinput);
        Controls.Add(lblinput);
        Name = "Form1";
        groupBoxStatistics.ResumeLayout(false);
        groupBoxStatistics.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button brtnClear;

    private System.Windows.Forms.RichTextBox richTextBox;
    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.Button btnSend;

    private System.Windows.Forms.TextBox txtinput;

    private System.Windows.Forms.Label lblinput;

    #endregion

    private Label lblBaudRate;
    private Label lblPort;
    private Button btnOpen;
    private Label lblStatus;
    private Label comPort;
    private Label BaudRate;
    private ComboBox cmbPort;
    private ComboBox cmbBaudRate;
    private ComboBox cmbSendMode;
    private ComboBox cmbReceiveMode;
    private Label lblTxBytes;
    private Label lblRxBytes;
    private Label lblTxFrames;
    private Label lblRxFrames;
    private Button btnResetStatistics;
    private GroupBox groupBoxStatistics;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
}