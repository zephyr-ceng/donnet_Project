using System;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Text;
using WinForms_SerialPort.Services;
using WinForms_SerialPort.untils;
using System.Threading;
using System.Threading.Tasks;

namespace WinForms_SerialPort;


public partial class Form1 : Form
{
    public PortManager portManager = new(); // 实例化一个 PortManager 对象，用于管理串口通信。

    public Form1()
    {
        InitializeComponent(); // 创建窗体

        // 注册数据接收事件处理程序，某个事件触发时，调用 AppendReceivedFrameToUi 方法，刷新UI。
        portManager.DataReceived += AppendReceivedFrameToUi;
        InitSerialConfig(); // 端口检测
        InitDataMode(); // 数据显示模式初始化
        InitIntervalTimeBoxMode(); // 定时发送间隔初始化
    }

    /// <summary>
    /// 处理从数据源接收到的串口数据。
    /// </summary>
    /// <remarks>从工作线程调用时，会将操作封送到 UI 线程。</remarks>
    /// <param name="data">要追加到文本框中的串口数据。</param>
    private void AppendReceivedFrameToUi(byte[] data)
    {
        // 如果当前线程不是 UI 线程，则使用 Invoke 方法将操作封送到 UI 线程。
        if (InvokeRequired)
        {
            Invoke(() => AppendReceivedFrameToUi(data));
            return;
        }
        string time = DateTime.Now.ToString("HH:mm:ss.fff");

        // 接收到的数据根据接收模式（HEX 或 ASCII）进行不同的显示处理，并追加到 richTextBox 中，同时更新统计信息。
        string displayData = string.Equals(cmbReceiveMode.Text, "HEX", StringComparison.OrdinalIgnoreCase)
            ? DataConverter.BytesToHex(data)
            : DataConverter.BytesToString(data);
        try
        {
            richTextBox.SelectionColor = Color.Green; // 设置接收数据的颜色为绿色
            AppendLog("RX", displayData);
            //richTextBox.ScrollToCaret(); // 滚动到最新的接收数据
            UpdateStatistics();

        }
        catch (Exception ex)
        {
            richTextBox.SelectionColor = Color.Red; // 设置接收数据失败的颜色为红色
            AppendLog("ERROR", $"接收数据失败：{ex.Message}");
        }
    }

    private void btnSend_Click(object sender, EventArgs e)
    {
        SendCurrentData();

    }

    private bool SendCurrentData(bool showMessage = true)
    {
        string inputText = txtinput.Text;

        if (string.IsNullOrWhiteSpace(inputText))
        {
            if (showMessage)
                MessageBox.Show("请输入数据");

            return false;
        }

        if (!portManager.IsOpen)
        {
            if (showMessage)
                MessageBox.Show("请先打开串口");

            return false;
        }

        try
        {
            if (string.Equals(cmbSendMode.Text, "HEX",
                    StringComparison.OrdinalIgnoreCase))
            {
                byte[] data = DataConverter.HexToBytes(inputText);

                portManager.SendData(data);

                AppendLog("TX", DataConverter.BytesToHex(data));
            }
            else if (string.Equals(cmbSendMode.Text, "ASCII",
                         StringComparison.OrdinalIgnoreCase))
            {
                portManager.SendData(inputText);

                AppendLog("TX", inputText);
            }
            else
            {
                if (showMessage)
                    MessageBox.Show("请选择有效的发送格式");

                return false;
            }

            UpdateStatistics();
            return true;
        }
        catch (Exception ex)
        {
            AppendLog("ERROR", $"发送数据失败：{ex.Message}");
            return false;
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
    /// 初始化发送和接收模式选项，并默认选择 ASCII 模式。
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

    private void InitIntervalTimeBoxMode()
    {
        IntervalTimeBox.Items.Clear();
        IntervalTimeBox.Items.AddRange(new object[]
        {
            "100ms",
            "200ms",
            "500ms",
            "1000ms",
            "2000ms"
        });
        IntervalTimeBox.SelectedIndex = 3;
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
        if (portManager.IsOpen)
        {
            try
            {
                portManager.Close();
                btnOpen.Text = "打开串口";
                lblStatus.Text = "端口未连接";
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
            portManager.Open(portName, baudRate);
            btnOpen.Text = "关闭串口";
            lblStatus.Text = "端口已连接";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"串口打开失败：{ex.Message}");
        }
    }


    /// <summary>
    /// 处理清零统计按钮的点击事件，重置统计数据并刷新界面显示。
    /// </summary>
    /// <param name="sender">触发事件的对象。</param>
    /// <param name="e">事件参数。</param>
    private void btnResetStatistics_Click(object sender, EventArgs e)
    {
        portManager.ResetStatistics();

        UpdateStatistics();
    }


    /// <summary>
    /// 更新界面上显示的发送和接收字节数、帧数。
    /// </summary>
    private void UpdateStatistics()
    {
        lblTxBytes.Text = portManager.TxBytes.ToString();
        lblRxBytes.Text = portManager.RxBytes.ToString();

        lblTxFrames.Text = portManager.TxFrames.ToString();
        lblRxFrames.Text = portManager.RxFrames.ToString();
    }


    private void AppendLog(string type, string content)
    {
        string time = DateTime.Now.ToString("HH:mm:ss.fff");

        // 记录当前文本末尾的位置
        int start = richTextBox.TextLength;

        // 追加时间戳
        richTextBox.SelectionColor = Color.Gray;
        richTextBox.AppendText($"[{time}] ");

        // 根据日志类型设置颜色
        switch (type)
        {
            case "RX":
                richTextBox.SelectionColor = Color.Green;
                break;

            case "TX":
                richTextBox.SelectionColor = Color.Blue;
                break;

            case "ERROR":
                richTextBox.SelectionColor = Color.Red;
                break;

            default:
                richTextBox.SelectionColor = Color.Black;
                break;
        }

        // 追加日志内容
        richTextBox.AppendText($"{type}: {content}{Environment.NewLine}");

        // 恢复默认颜色
        richTextBox.SelectionColor = richTextBox.ForeColor;

        // 自动滚动
        richTextBox.SelectionStart = richTextBox.TextLength;
        richTextBox.ScrollToCaret();
    }


    private const int MaxLogLength = 10000; // 最大日志长度，超过此长度时将清除旧日志

    private void saveLog_Click(object sender, EventArgs e)
    {
        SaveFileDialog saveDialog = new SaveFileDialog();
        saveDialog.Title = "保存串口通信日志";
        saveDialog.Filter = "文本文件 (*.txt)|*.txt";
        saveDialog.FileName = $"SerialLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

        // 用户点击保存
        if (saveDialog.ShowDialog() == DialogResult.OK)
        {
            // 检查日志行数
            if (richTextBox.Lines.Length > MaxLogLength)
            {
                string[] lines = richTextBox.Lines;

                // 保留最后 1000 行
                richTextBox.Lines = lines.Skip(
                    lines.Length - MaxLogLength
                ).ToArray();
            }

            File.WriteAllText(
                saveDialog.FileName,
                richTextBox.Text,
                Encoding.UTF8
            );

            MessageBox.Show("日志保存成功！");
        }
    }

    private CancellationTokenSource? _sendCts; // 用于取消自动发送任务的 CancellationTokenSource
    private bool _isAutoSending = false; // 标记当前是否处于自动发送状态
    private async void btnAutoSend_Click(object sender, EventArgs e)
    {
        if (!_isAutoSending)
        {
            string intervalText = IntervalTimeBox.Text.Trim(); // 获取用户输入的发送间隔文本，并去除首尾空格
            if (intervalText.EndsWith("ms", StringComparison.OrdinalIgnoreCase))
                intervalText = intervalText.Substring(0, intervalText.Length - 2).Trim();

            // 检查发送间隔是否为有效的正整数
            if (!int.TryParse(intervalText, out int interval) || interval <= 0)
            {
                MessageBox.Show("请输入有效的发送间隔（毫秒，且必须大于 0）。");
                return;
            }

            // 尚未开始发送：更新状态和按钮提示，并创建本次任务专用的取消令牌。
            _isAutoSending = true;
            btnAutoSend.Text = "停止自动发送";

            _sendCts = new CancellationTokenSource();

            try
            {
                // 启动并等待循环；循环结束前，当前异步事件处理程序会在此等待。
                await SendLoopAsync(interval, _sendCts.Token);
            }
            catch (OperationCanceledException)
            {
                // 用户主动停止时，可取消的延时会抛出此异常；这里将其视为正常停止。
            }
            finally
            {
                // 不论循环如何结束，都恢复按钮和状态，并释放取消令牌资源。
                _isAutoSending = false;
                btnAutoSend.Text = "自动发送";

                _sendCts?.Dispose(); // 释放取消令牌资源，防止内存泄漏
                _sendCts = null;
            }
        }
        else
        {
            // 已在发送：发出取消请求，循环会在下一次可取消操作时停止。
            _sendCts?.Cancel();
        }
    }

    private async Task SendLoopAsync(int interval, CancellationToken token)
    {
        // 未收到取消请求时，持续发送当前数据。
        while (!token.IsCancellationRequested)
        {
            // 发送失败则结束循环。
            bool success = SendCurrentData();

            if (!success)
                break;

            // 等待指定间隔；取消令牌也能中断这次等待。
            await Task.Delay(interval, token);
        }
    }
}