namespace donnet_base;

public sealed class EventDemo
{
    public delegate void EventHandler(); // 定义 EventHandler 委托,无参
    public event EventHandler? SomethingHappened; // 声明 SomethingHappened 事件
    public void RaiseSomethingHappened()
    {
        Console.WriteLine("正在触发事件...");
        SomethingHappened?.Invoke(); // 触发事件，按顺序调用注册的委托
    }

    private static void HandleSomethingHappenedA()
    {
        Console.WriteLine("事件处理程序已执行A。");
    }

    private static void HandleSomethingHappenedB()
    {
        Console.WriteLine("事件处理程序已执行B。");
    }
    
    public static void Run()
    {
        var demo = new EventDemo();
        demo.SomethingHappened += HandleSomethingHappenedA; // 注册事件A，相当于将方法付给了委托，然后事件绑定了这委托
        demo.SomethingHappened += HandleSomethingHappenedB; // 注册事件B, 将事件绑定委托B
        demo.RaiseSomethingHappened(); // 触发事件，触发后会执行 HandleSomethingHappened
        demo.RaiseSomethingHappened(); // 再次触发事件
    }
}


// 自定义事件参数，用来携带温度值。
public sealed class TemperatureChangedEventArgs(double temperature) : EventArgs
{
    public double Temperature { get; } = temperature;
}

public sealed class TemperatureSensor
{
    // EventHandler<T> 的参数依次是事件发送者和事件数据。
    public event EventHandler<TemperatureChangedEventArgs>? TemperatureChanged;

    private void SetTemperature(double temperature)
    {
        // this 指当前 TemperatureSensor 实例；将发送者和温度数据传给所有订阅者。
        TemperatureChanged?.Invoke(this, new TemperatureChangedEventArgs(temperature));
    }

    public static void Run()
    {
        var sensor = new TemperatureSensor();
        // 订阅事件：sender 是触发事件的 sensor，e 中包含温度值。
        sensor.TemperatureChanged +=
            (sender, e) => Console.WriteLine($"发送者：{sender}，温度：{e.Temperature}");
        sensor.SetTemperature(25); // 更新温度并触发事件。
    }
    
    /* main：TemperatureSensor.Run();
     * PS: 发送者：donnet_base.TemperatureSensor，温度：25
     */
}




