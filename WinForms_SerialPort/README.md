# WinForms 串口通信学习项目

## 1. 项目简介

这是一个用于学习 C#、.NET 10 和 Windows Forms（WinForms）的串口通信练习项目。程序可以打开和关闭串口、发送 ASCII 或 HEX 数据、接收并显示数据，并统计收发字节数和帧数。

项目适合沿着一次具体操作理解 WinForms 事件、C# 委托与事件、串口字节读写、数据缓存和 UI 线程切换。

## 2. 项目结构与职责

| 路径 | 职责 | 可以重点阅读 |
|---|---|---|
| `WinForms_SerialPort/Program.cs` | 应用程序入口 | 初始化 WinForms 并创建主窗体 |
| `WinForms_SerialPort/Form/Form1.cs` | 窗体逻辑 | 按钮事件、ASCII/HEX 选择、接收数据渲染、统计刷新 |
| `WinForms_SerialPort/Form/Form1.Designer.cs` | 窗体控件与布局 | 创建控件，以及将按钮 Click 事件绑定到处理方法 |
| `WinForms_SerialPort/SerialPortService/SerialPortService.cs` | 串口通信实现；文件中的类名为 `PortManager` | 打开/关闭、读写字节、CRLF 分帧、事件通知和统计 |
| `WinForms_SerialPort/untils/DataConverter.cs` | 数据格式转换 | HEX 文本转字节数组，以及字节数组转 HEX/ASCII |
| `WinForms_SerialPort/WinForms_SerialPort.csproj` | 项目配置 | 目标框架、WinForms 和 `System.IO.Ports` 依赖 |

## 3. 当前程序的数据流

### 3.1 发送数据

```text
用户点击发送按钮
  → btnSend_Click
  → 检查输入内容和串口是否已打开
  → ASCII：PortManager.SendData(string)
	 HEX：DataConverter.HexToBytes → PortManager.SendData(byte[])
  → SerialPort.Write 写入字节
  → 更新发送统计
  → 窗体显示发送记录并刷新统计标签
```

串口最终传输的是字节。ASCII 模式由 `PortManager` 将字符串按 ASCII 编码转换为字节；HEX 模式由 `DataConverter` 将输入的十六进制文本解析为字节数组。

### 3.2 接收和显示数据

```text
外部设备发送字节
  → SerialPort.DataReceived 自动触发
  → PortManager.ReadParseIncomingData 读取并缓存字节
  → 按 CRLF 拆出完整帧
  → PortManager.DataReceived 事件传递 byte[]
  → Form1.AppendReceivedFrameToUi
  → 切回 UI 线程，按 ASCII/HEX 格式显示并刷新统计
```

串口接收回调不保证运行在 UI 线程上。`AppendReceivedFrameToUi` 使用 `Invoke` 将界面更新切回 UI 线程，避免从后台线程直接操作 WinForms 控件。

## 4. CRLF 结束符与接收缓存

当前接收逻辑把 `CRLF`（回车加换行，即 `\r\n`，HEX 为 `0D 0A`）作为一帧数据的结束标记。

- **发送端不会自动追加 CRLF。** 如果希望接收端按当前规则识别完整帧，发送内容必须包含结束符：ASCII 输入中包含回车换行，或 HEX 输入末尾包含 `0D 0A`。
- 串口数据可能分多次到达。例如先收到 `HEL`，之后收到 `LO\r`，最后收到 `\n`。服务会把这些字节追加到 `_receiveBuffer`，等结束符齐全后才交付 `HELLO` 这一帧。
- 如果缓存中没有完整的 `\r\n`，未完成的数据会留在缓存中等待后续数据；一次读取中有多帧时，服务会循环拆分并逐帧通知窗体。
- 交给窗体的帧数据不包含 `CRLF`；接收字节数统计包含 `CRLF`，接收帧数则在解析出完整帧时增加。
- 因为分帧规则固定为 `CRLF`，不带该结束符的数据不会交给窗体；如果二进制载荷本身包含 `0D 0A`，也可能被误认为帧边界。实际协议应根据帧格式选择合适的分帧规则。

## 5. Form 创建前后的调用链

### 5.1 创建窗体之前：程序启动和事件注册

```text
Program.Main
  → ApplicationConfiguration.Initialize()
  → new Form1()
	  → 初始化 Form1 字段：创建 PortManager
		  → PortManager 构造函数
			  → 创建 System.IO.Ports.SerialPort
			  → _port.DataReceived += ReadParseIncomingData
	  → Form1 构造函数
		  → InitializeComponent()
			  → 创建控件并绑定按钮 Click 事件
		  → portManager.DataReceived += AppendReceivedFrameToUi
		  → InitSerialConfig()
		  → InitDataMode()
  → Application.Run(form)
	  → 显示窗体并开始处理用户操作
```

这里有两次不同的事件订阅：

1. `PortManager` 订阅底层串口对象的 `SerialPort.DataReceived`。串口打开并收到字节后，.NET 会调用 `ReadParseIncomingData`。
2. `Form1` 订阅 `PortManager.DataReceived`。服务解析出完整帧后，通过事件通知窗体调用 `AppendReceivedFrameToUi`。

`+=` 只是登记回调方法，不会立即调用该方法。窗体构造期间完成的是对象创建和事件注册；此时串口尚未打开。

### 5.2 窗体显示之后：用户操作与数据流转

**打开或关闭串口：**

```text
点击打开/关闭按钮
  → btnOpen_Click
  → portManager.Open(...) 或 portManager.Close()
  → PortManager 设置串口参数并调用 SerialPort.Open/Close
  → Form1 更新连接状态
```

**发送数据：**

```text
点击发送按钮
  → btnSend_Click
  → 根据 ASCII/HEX 模式处理输入
  → portManager.SendData(...)
  → SerialPort.Write(...)
```

**接收数据并渲染：**

```text
串口收到字节（不是按钮点击本身）
  → SerialPort.DataReceived
  → ReadParseIncomingData
  → 缓存并解析 CRLF 完整帧
  → PortManager 触发自己的 DataReceived 事件
  → Form1 的 AppendReceivedFrameToUi 收到 byte[]
  → Invoke 切回 UI 线程
  → 转成 ASCII/HEX，追加到 RichTextBox，刷新统计标签
```

因此，点击“发送”会调用 `btnSend_Click` 并向串口写数据，但不会直接调用 `ReadParseIncomingData` 或 `AppendReceivedFrameToUi`。只有串口实际收到字节时，底层 `SerialPort.DataReceived` 才会触发；只有服务解析出完整的 `CRLF` 帧后，窗体的渲染方法才会被间接调用。