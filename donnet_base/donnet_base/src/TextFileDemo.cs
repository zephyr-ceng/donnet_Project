using System.Text;

namespace donnet_base;

/// <summary>
/// 演示文本文件的读取、追加和复写。
/// </summary>
public static class TextFileDemo
{
    public static void Run()
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "src", "sample.txt");

        if (!File.Exists(filePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            File.WriteAllText(filePath, "第一行：示例文本\n第二行：用于演示文件操作\n", Encoding.UTF8);
        }

        Console.WriteLine("读取文件：");
        Console.WriteLine(File.ReadAllText(filePath));

        File.AppendAllText(filePath, "第三行：追加的内容\n", Encoding.UTF8);
        Console.WriteLine("追加后读取：");
        Console.WriteLine(File.ReadAllText(filePath));

        File.WriteAllText(filePath, "复写后的新内容\n", Encoding.UTF8);
        Console.WriteLine("复写后读取：");
        Console.WriteLine(File.ReadAllText(filePath));
    }
}
