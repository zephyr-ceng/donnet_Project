using System;
using System.Collections.Generic;

namespace donnet_base;

// 使用索引器封装列表，让调用方通过方括号读写元素。
public class NameList
{
    private readonly List<string> _names = new();
    
    // 索引器通过 this 和参数定义；get 读取元素，set 写入元素。
    public string this[int index]
    {
        get => _names[index];
        set => _names[index] = value;
    }

    public int Count => _names.Count;

    public void Add(string name)
    {
        _names.Add(name);
    }
}

// 索引器使用示例。
public static class IndexerDemo
{
    public static void Run()
    {
        var names = new NameList();
        names.Add("小明");
        names.Add("小红");

        // 通过索引器读取，写法类似数组，但实际访问由 get 实现。
        Console.WriteLine(names[0]);

        // 通过索引器赋值，实际执行 set，value 的值为"小蓝"。
        names[1] = "小蓝";
        Console.WriteLine(names[1]);
        Console.WriteLine($"共有 {names.Count} 个名字");
    }
}
