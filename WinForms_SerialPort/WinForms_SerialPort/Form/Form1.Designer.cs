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
        lblStatus.Location = new Point(321, 175);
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
        BaudRate.Location = new Point(23, 226);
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
        cmbBaudRate.Location = new Point(87, 223);
        cmbBaudRate.Name = "cmbBaudRate";
        cmbBaudRate.Size = new Size(121, 25);
        cmbBaudRate.TabIndex = 15;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 661);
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
}