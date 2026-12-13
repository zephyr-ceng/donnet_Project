using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Threading;


namespace WinForms_SerialPort.Services
{
    public class SerialPortService
    {
        //构造函数的初始化
        private readonly SerialPort _serialPort;


        private readonly List<byte> _receiveBuffer = new(); // 存储接收到的数据
        private readonly object _receiveLock = new(); // 锁对象，用于线程安全访问 _receivedData
        //构造函数

        /// <summary>
        /// Initializes a new instance of the <see cref="SerialPortService"/> class and subscribes to serial
        /// data-received events.
        /// </summary>
        public SerialPortService()
        {
            _serialPort = new SerialPort();
            _serialPort.DataReceived += OnDataReceived; // 订阅数据接收事件
        }

        public event Action<byte[]>? DataReceived; // 数据接收事件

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
                // 1. 获取串口接收缓冲区中当前可读取的字节数
                int bytesToRead = _serialPort.BytesToRead;

                // 2. 没有可读取的数据时直接结束本次处理
                if (bytesToRead <= 0)
                    return;

                // 3. 按待读取字节数创建临时缓冲区
                byte[] buffer = new byte[bytesToRead];

                // 4. 从串口读取字节到临时缓冲区，并记录实际读取数量
                int bytesRead = _serialPort.Read(
                    buffer,
                    0,
                    buffer.Length
                );

                // 5. 检查实际读取长度，避免处理空数据
                if (bytesRead <= 0)
                    return;

                // 统计实际接收的字节数，包含 CRLF
                Interlocked.Add(ref _rxBytes, bytesRead);

                // 6. 暂存本次解析出的完整数据帧
                List<byte[]> completedFrames = new();

                lock (_receiveLock)
                {
                    // 7. 将本次实际读取的字节拼接到接收缓存，等待组成完整数据帧
                    for (int i = 0; i < bytesRead; i++)
                    {
                        _receiveBuffer.Add(buffer[i]);
                    }

                    // 8. 查找缓存中的完整数据帧（以 \r\n 作为结束标记）
                    while (true)
                    {
                        int endIndex = _receiveBuffer.IndexOf((byte)'\r');

                        if (endIndex < 0)
                            break;

                        if (endIndex + 1 >= _receiveBuffer.Count)
                            break;

                        if (_receiveBuffer[endIndex + 1] != (byte)'\n')
                        {
                            _receiveBuffer.RemoveAt(endIndex);
                            continue;
                        }

                        // 9. 提取不包含 \r\n 的数据帧
                        byte[] frameBytes = _receiveBuffer
                            .GetRange(0, endIndex)
                            .ToArray();

                        completedFrames.Add(frameBytes);
                        Interlocked.Increment(ref _rxFrames);

                        // 10. 从接收缓存中移除已经处理的数据帧及其结束标记
                        _receiveBuffer.RemoveRange(0, endIndex + 2);
                    }
                }



                // 11. 在锁外通知订阅者，避免回调期间占用接收缓存锁
                foreach (byte[] frame in completedFrames)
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


        private long _txBytes;
        private long _rxBytes;

        private long _txFrames;
        private long _rxFrames;

        public long TxBytes => Interlocked.Read(ref _txBytes);
        public long RxBytes => Interlocked.Read(ref _rxBytes);
        public long TxFrames => Interlocked.Read(ref _txFrames);
        public long RxFrames => Interlocked.Read(ref _rxFrames);

        public void SendData(string data)
        {
            if (!_serialPort.IsOpen)
            {
                throw new InvalidOperationException("串口未打开");
            }

            if (string.IsNullOrEmpty(data))
                return;

            byte[] bytes = Encoding.ASCII.GetBytes(data);

            SendData(bytes);
        }

        public void SendData(Byte[] data)
        {
            if (!_serialPort.IsOpen)
            {
                throw new InvalidOperationException("串口未打开");
            }

            if (data == null || data.Length == 0)
            {
                return; // 如果数据为空或长度为0，则直接返回，不发送任何数据
            }
            _serialPort.Write(data, 0, data.Length);
            Interlocked.Add(ref _txBytes, data.Length);
            Interlocked.Increment(ref _txFrames);
        }

        public void ResetStatistics()
        {
            Interlocked.Exchange(ref _txBytes, 0);
            Interlocked.Exchange(ref _rxBytes, 0);

            Interlocked.Exchange(ref _txFrames, 0);
            Interlocked.Exchange(ref _rxFrames, 0);
        }


    }
}
