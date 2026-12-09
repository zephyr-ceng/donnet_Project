/*
 * 文件说明：定义 Graphics 和 Square 图形类，示范字段、方法、构造函数、
 * XML 文档注释、数组遍历以及 ref 参数的使用。
 */


﻿namespace donnet_base; // 同项目的命名空间
 // 这是单行注释
 /// 这是xml格式的注释
public class Graphics
{
    private int _perimeter = 50; // 私有变量需要 "_"开头，仅在自身调用
    public int Width = 10; // 需要大写字母开头
    public int Height = 20; 

    /// <summary>
    /// 计算两个整数的和。
    /// </summary>
    /// <param name="a">参与相加的第一个整数。</param>
    /// <param name="b">参与相加的第二个整数。</param>
    /// <returns>两个整数的和。</returns>
    public int Sum(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// 计算两个整数的乘积。
    /// </summary>
    /// <param name="a">参与相乘的第一个整数。</param>
    /// <param name="b">参与相乘的第二个整数。</param>
    /// <returns>两个整数的乘积。</returns>
    public int Product(int a, int b)
    {
        return a * b;
    }

    /// <summary>
    /// 输出当前图形对象的周长字段。
    /// </summary>
    public void Print()
    {
        Console.WriteLine($"{_perimeter}");
    }
}


public class Square
{
    /*同类名的构造函数*/
    public Square(int width, int height)
    {
        
        Width = width;
        Height = height;
    }

    private int Width { get; set; }
    private int Height { get; set; }

    public int[] Array = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

    /// <summary>
    /// 输出正方形的宽度和高度。
    /// </summary>
    public void PrintPerimeter()
    {
        Console.WriteLine($"{Width}x{Height} = {Width * Height}");
    }

    public void ForArray()
    {
        foreach (var item in this.Array)
        {
            Console.Write(item);
        }
        Console.WriteLine();
    }

    /// <summary>
    /// ref 修饰的变量为引用，会改变原参数
    /// </summary>
    /// <param name="a">ref a</param>
    /// <param name="b">ref b </param>
    /// <returns></returns>
    public int RefArgs(ref int a, ref int b)
    {
        Console.WriteLine($"{a} + {b}");
        a = 300;
        b = 400;
        return  a + b;
    }
    // ref vs out 的区别：ref 要求变量在传递前必须已初始化；out 则不要求，但方法内部必须为 out 参数赋值后才能使用。
    
    
}
 

