using System;

namespace donnet_base;

// 定义一个委托类型：可引用接收两个整数并返回整数的方法。
public delegate int MathOperation(int left, int right);

/// <summary>
/// 演示声明委托、绑定方法以及通过委托调用方法。
/// </summary>
public static class DelegateDemo
{
    private static int Add(int left, int right)
    {
        return left + right;
    }

    private static int Multiply(int left, int right)
    {
        return left * right;
    }

    public static void Run()
    {
        // 将符合 MathOperation 签名的方法绑定到委托变量。
        MathOperation operation = Add;
        Console.WriteLine($"加法结果：{operation(3, 4)}");

        // 委托可以重新绑定到另一个匹配的方法。
        operation = Multiply;
        Console.WriteLine($"乘法结果：{operation(3, 4)}");

        // 多播委托可依次调用多个方法；返回值为最后一个方法的返回值。
        MathOperation operations = Add;
        operations += Multiply;
        Console.WriteLine($"多播委托返回值：{operations(3, 4)}");
    }
}
