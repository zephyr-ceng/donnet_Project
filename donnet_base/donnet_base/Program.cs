using System;
namespace donnet_base;

internal static class Program
{
    public static void Main(string[] args)
    {
        AnimalPrint.Run();
        TextFileDemo.Run();
        DelegateDemo.Run();
        EventDemo.Run();
        TemperatureSensor.Run();
        Console.ReadLine();
    }
}