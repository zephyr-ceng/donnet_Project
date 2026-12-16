namespace WinForms_SerialPort;

static class Program
{
    /// <summary>
    /// 应用程序的主入口点。
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // 如需自定义高 DPI 设置或默认字体等应用配置，请参阅官方说明。
        // https://aka.ms/applicationconfiguration
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}