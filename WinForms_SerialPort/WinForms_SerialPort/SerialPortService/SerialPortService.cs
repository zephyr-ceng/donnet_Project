using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;

namespace WinForms_SerialPort.Services
{
    public class SerialPortService
    {
        //构造函数的初始化
        private readonly SerialPort _serialPort;


        private readonly List<byte> _receivedBuffer = new(); // 存储接收到的数据
        private readonly object _receivedLock = new(); // 锁对象，用于线程安全访问 _receivedData
        //构造函数

        public SerialPortService()
        {
            _serialPort = new SerialPort();
            _serialPort.DataReceived += OnDataReceived; // 订阅数据接收事件
        }


        //private readonly SerialPort _serialPort = new SerialPort(); 

        public event Action<string>? DataReceived; // 数据接收事件

        public bool IsOpen => _serialPort.IsOpen; // 端口状态判断

       
        /// <summary>
        /// 事件触发后的处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //string data = _serialPort.ReadExisting();
            //DataReceived?.Invoke(data); // 订阅后触发


            try
            {
                // 1. 获取当前串口接收缓冲区中的字节数量
                int bytesToRead = _serialPort.BytesToRead;

                if (bytesToRead <= 0)
                    return;

                // 2. 读取原始字节
                byte[] buffer = new byte[bytesToRead];

                int bytesRead = _serialPort.Read(buffer,0,buffer.Length);

                if (bytesRead <= 0)
                    return;

                // 3. 保存已经解析完成的数据帧
                List<string> completedFrames = new();

                lock (_receivedLock)
                {
                    // 4. 将本次接收的数据追加到缓存
                    for (int i = 0; i < bytesRead; i++)
                    {
                        _receivedBuffer.Add(buffer[i]);
                    }

                    // 5. 查找完整的数据帧
                    while (true)
                    {
                        int endIndex = _receivedBuffer.IndexOf((byte)'\r');

                        // 没有找到回车符，说明数据帧尚未完整
                        if (endIndex < 0)
                            break;

                        // 回车符后面还没有数据，等待下一次接收
                        if (endIndex + 1 >= _receivedBuffer.Count)
                            break;

                        // 检查回车符后面是否为换行符
                        if (_receivedBuffer[endIndex + 1] != (byte)'\n')
                        {
                            // 不是完整的 CRLF，移除这个回车符
                            _receivedBuffer.RemoveAt(endIndex);
                            continue;
                        }

                        // 6. 提取完整数据帧，不包含 \r\n
                        byte[] frameBytes = _receivedBuffer
                            .GetRange(0, endIndex)
                            .ToArray();

                        // 7. 将字节转换成字符串
                        string frame = Encoding.UTF8.GetString(frameBytes);

                        completedFrames.Add(frame);

                        // 8. 从缓存中删除已经处理的数据，包括 \r\n
                        _receivedBuffer.RemoveRange(0, endIndex + 2);
                    }
                }

                // 9. 在锁外触发事件
                foreach (string frame in completedFrames)
                {
                    DataReceived?.Invoke(frame);
                }
            }
            catch (Exception ex)
            {
                // 处理异常，例如记录日志或显示错误消息
                Console.WriteLine($"Error receiving data: {ex.Message}");

            }

        }

        public void Open(string portName, int baudRate)
        {
            if (_serialPort.IsOpen)
            {
                throw new InvalidOperationException("串口已打开");
            }

            // 设置串口参数：波特率、数据位、停止位、校验位等
            _serialPort.PortName = portName;
            _serialPort.BaudRate = baudRate;
            _serialPort.DataBits = 8;
            _serialPort.StopBits = StopBits.One;
            _serialPort.Parity = Parity.None; 

            _serialPort.Open();
        }

        public void Close()
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
        }
        // SendData可以传输字符串和 hex数据
        public void SendData(string data)
        {
            if (!_serialPort.IsOpen)
            {
                throw new InvalidOperationException("串口未打开");
            }
            _serialPort.Write(data);
        }

        public void SendData(Byte[] data)
        {
            if (!_serialPort.IsOpen)
            {
                throw new InvalidOperationException("串口未打开");
            }
            _serialPort.Write(data, 0, data.Length);
        }

    }
}
