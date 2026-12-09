namespace donnet_base;

/*动物类*/
public class Animals(string name)
{
    protected string Name { get; } = name;
    protected void SayHello()
    {
        Console.WriteLine($"Hello , {Name}!");
        Console.WriteLine("这是一个动物类");
    }
}

public class Tiger(string name, sbyte age) : Animals(name)
{
    protected sbyte Age { get; } = age;

    public void SayHallo()
    {
        Console.WriteLine($"我是老虎，我的名字是 {base.Name}，今年 {Age} 岁。"); 
    }

    public void Speed()
    {
        Console.WriteLine($"老虎 {base.Name} 正在快速奔跑。");
    }
}

public class Cat(string name, sbyte age) : Tiger(name, age)
{
    private const string Color = "white";

    // new 关键字隐藏父类方法,使用自己的属性;
    public new void SayHallo()
    {
        // tiger中有 SayHallo 方法，会优先调用 Tiger 的 SayHallo 方法
        base.SayHallo(); // 调用 Tiger 的 SayHallo
    }

    public void SayInfo()
    {
        Console.WriteLine($"我的名字是{Name},颜色是 {Color}, 年龄是{Age}岁");
    }
}

public static class AnimalPrint
{
    public static void Run()
    {
        var res = new Tiger("jack", 8);
        res.SayHallo();
        res.Speed(); // 调用公开方法
        // res.SayHello(); 非公开方法，无法访问

        var result = new Cat("喵喵", 5);
        result.SayHallo();
        result.Speed(); // cat继承至tiger,所以能直接调用speed方法
        result.SayInfo(); 
    }
}



