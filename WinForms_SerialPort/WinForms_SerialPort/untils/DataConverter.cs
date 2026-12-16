using System;
using System.Collections.Generic;
using System.Text;

namespace WinForms_SerialPort.untils
{
    /// <summary>
    /// 字符处理类
    /// </summary>
    internal class DataConverter
    {
        /// <summary>
        /// 将表示数字的字符串转换为字节。
        /// </summary>
        /// <param name="str">需要转换的字符串。</param>
        /// <returns>转换得到的字节值。</returns>
        /// <exception cref="ArgumentException">输入字符串为空或为 null 时抛出。</exception>
        /// <exception cref="FormatException">输入字符串不是有效的字节数值时抛出。</exception>
        public static byte stringToByte(string str)
        {
            // 检查输入字符串是否为 null 或空
            if (string.IsNullOrEmpty(str))
                throw new ArgumentException("Input string cannot be null or empty.", nameof(str));
            // 尝试将字符串转换为字节
            if (!byte.TryParse(str, out byte result))
                throw new FormatException($"Input string '{str}' is not a valid byte."); // 如果转换失败，抛出格式异常
            return result;
        }
        /// <summary>
        /// HEX 字符串转字节数组
        /// 例如："01 03 00 00" -> { 0x01, 0x03, 0x00, 0x00 }
        /// </summary>
        public static byte[] HexToBytes(string hex)
        {
            string cleanHex = hex.Replace(" ", "")
                                 .Replace("\r", "")
                                 .Replace("\n", "")
                                 .Replace("\t", "");

            if (cleanHex.Length % 2 != 0)
            {
                throw new FormatException("HEX 数据必须由偶数个字符组成");
            }

            byte[] result = new byte[cleanHex.Length / 2];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = Convert.ToByte(
                    cleanHex.Substring(i * 2, 2),
                    16
                );
            }

            return result;
        }

        /// <summary>
        /// 字节数组转 HEX 字符串
        /// </summary>
        public static string BytesToHex(byte[] data)
        {
            return BitConverter.ToString(data).Replace("-", " ");
        }

        /// <summary>
        /// 字节数组转 ASCII 字符串
        /// </summary>
        public static string BytesToString(byte[] data)
        {
            return Encoding.ASCII.GetString(data);
        }
    }
}
