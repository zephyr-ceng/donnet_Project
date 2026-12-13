using WinForms_SerialPort.Services;
using System.IO.Ports;
using WinForms_SerialPort.untils;

namespace WinForms_SerialPort;


public partial class Form1 : Form
{
    public SerialPortService serialService = new();

    public Form1()
    {
        InitializeComponent(); // 创建窗体
        serialService.DataReceived += OnSerialDataReceived; // 数据更新
        InitSerialConfig(); // 端口检测
        InitDataMode(); // 数据显示模式初始化
    }

    /// <summary>
    /// 处理从数据源接收到的串口数据。
    /// </summary>
    /// <remarks>从工作线程调用时，会将操作封送到 UI 线程。</remarks>
    /// <param name="data">要追加到文本框中的串口数据。</param>
    private void OnSerialDataReceived(byte[] data)
    {
        // InvokeRequired 属性用于检查当前线程是否是创建控件的线程。如果不是，则需要使用 Invoke 方法将操作封送到 UI 线程。
        if (InvokeRequired)
        {
            Invoke(() => OnSerialDataReceived(data));
            return;
        }

        string displayData = string.Equals(cmbReceiveMode.Text, "HEX", StringComparison.OrdinalIgnoreCase)
            ? DataConverter.BytesToHex(data)
            : DataConverter.BytesToString(data);

        richTextBox.AppendText($"[RX]: {displayData}{Environment.NewLine}");
        UpdateStatistics();
    }

    private void btnSend_Click(object sender, EventArgs e)
    {
        string inputText = txtinput.Text;
        if (string.IsNullOrWhiteSpace(inputText))
        {
            MessageBox.Show("请输入数据");
            return;
        }

        if (!serialService.IsOpen)
        {
            MessageBox.Show("请先打开串口");
            return;
        }


        // 处理发送数据的逻辑，根据选择的发送模式（HEX 或 ASCII）进行不同的处理
        try
        {
            // 如果为 HEX 模式，则将输入的十六进制字符串转换为字节数组并发送；如果为 ASCII 模式，则直接发送字符串。
            if (string.Equals(cmbSendMode.Text, "HEX", StringComparison.OrdinalIgnoreCase))
            {
                byte[] data = DataConverter.HexToBytes(inputText);
                serialService.SendData(data);
                richTextBox.AppendText($"[TX]：{DataConverter.BytesToHex(data)}{Environment.NewLine}");
            }
            else if (string.Equals(cmbSendMode.Text, "ASCII", StringComparison.OrdinalIgnoreCase))
            {
                serialService.SendData(inputText);
                richTextBox.AppendText($"[TX]：{inputText}{Environment.NewLine}");
            }
            else
            {
                MessageBox.Show("请选择有效的发送格式");
            }
            UpdateStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"发送数据失败：{ex.Message}");
        }

    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        richTextBox.Clear();
    }

    /// <summary>
    /// 设置端口和波特率
    /// </summary>
    private void InitSerialConfig()
    {
        // 获取当前可用串口
        string[] ports = SerialPort.GetPortNames();

        cmbPort.Items.Clear();
        cmbPort.Items.AddRange(ports);

        if (cmbPort.Items.Count > 0)
        {
            cmbPort.SelectedIndex = 0;
        }

        // 初始化波特率
        cmbBaudRate.Items.Clear();

        cmbBaudRate.Items.AddRange(new object[]
        {
        "9600",
        "19200",
        "38400",
        "57600",
        "115200"
        });

        cmbBaudRate.SelectedItem = "115200";
    }

    /// <summary>
    /// Initializes the send and receive mode options with ASCII and HEX, selecting ASCII by default.
    /// </summary>
    private void InitDataMode()
    {
        cmbSendMode.Items.Clear();
        cmbSendMode.Items.AddRange(new object[]
        {
            "ASCII",
            "HEX"
        });

        cmbSendMode.SelectedIndex = 0;

        cmbReceiveMode.Items.Clear();
        cmbReceiveMode.Items.AddRange(new object[]
        {
            "ASCII",
            "HEX"
        });

        cmbReceiveMode.SelectedIndex = 0;
    }

    private void btnOpen_Click(object sender, EventArgs e)
    {
        // 波特率和端口号的检查
        string portName = cmbPort.Text;
        if (string.IsNullOrWhiteSpace(portName))
        {
            MessageBox.Show("请选择串口");
            return;
        }

        if (!int.TryParse(cmbBaudRate.Text, out int baudRate))
        {
            MessageBox.Show("请选择有效的波特率");
            return;
        }

        /* 当前端口状态为打开时，显示为“关闭串口” */
        if (serialService.IsOpen)
        {
            try
            {
                serialService.Close();
                btnOpen.Text = "打开串口";
                lblStatus.Text = "未连接";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"串口操作失败：{ex.Message}");
            }

            return;
        }

        // 打开串口
        try
        {
            serialService.Open(portName, baudRate);
            btnOpen.Text = "关闭串口";
            lblStatus.Text = "已连接";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"串口打开失败：{ex.Message}");
        }
    }

    private void btnResetStatistics_Click(object sender, EventArgs e)
    {
        serialService.ResetStatistics();

        UpdateStatistics();
    }

    private void UpdateStatistics()
    {
        lblTxBytes.Text = serialService.TxBytes.ToString();
        lblRxBytes.Text = serialService.RxBytes.ToString();

        lblTxFrames.Text = serialService.TxFrames.ToString();
        lblRxFrames.Text = serialService.RxFrames.ToString();
    }


}