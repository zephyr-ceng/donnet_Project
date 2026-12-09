# C# 类的基本语法

本文结合项目中的 `Animals`、`Tiger` 和 `Cat`，简要说明继承关系、构造链、成员可见性、`base`、`new` 和基本调用逻辑。
## 1.成员可见性关键字

| 关键字 | 可访问范围 | 常见用途 |
|---|---|---|
| `public` | 任何代码 | 对外提供类型、属性和方法 |
| `private` | 仅当前类 | 保存不允许外部或子类直接访问的数据 |
| `protected` | 当前类及其派生类 | 允许子类复用，但不对外公开 |
| `internal` | 同一程序集 | 程序集内部共享，不向外部公开 |
| `protected internal` | 同程序集，或跨程序集中的派生类 | 两种范围按“或”判断 |
| `private protected` | 同程序集中的派生类 | 更严格的受保护访问 |

不写访问修饰符时，类型成员通常默认为 `private`。

```csharp
public class Animals
{
    public string Name;
    protected int Age;  // 派生类可访问
    private string _ClassName = "这是一个动物类";

    public void SayHello()
    {
        Console.WriteLine($"Hello, {Name}!");
    }
}
```
优先使用私有字段保存内部状态，再通过公开或受保护的属性或方法提供受控访问。

## 2.继承关系

- C# 类只能直接继承一个类，但一个类可以实现多个接口。
- `base` 表示当前对象的直接基类部分，可用于显式调用基类成员或构造函数，会优先找最近的基类

```csharp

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
        base.SayHallo(); // base指代基类 Tiger
    }

    public void SayInfo()
    {
        Console.WriteLine($"我的名字是{Name},颜色是 {Color}, 年龄是{Age}");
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
        result.SayInfo(); 
        result.Speed(); // cat继承至tiger,所以能直接调用speed方法
    }
}
```
## 4.多态

多态指同一个行为接口可以根据对象的实际类型执行不同实现。变量使用基类类型声明时，仍可以通过运行时对象调用派生类的实现。

```csharp
public class Animals
{
    // 基类使用 `virtual` 声明可重写的方法。
    public virtual void Speak()
    {
        Console.WriteLine("动物发出声音");
    }
}

public class Tiger : Animals
{
    // 派生类使用 `override` 提供自己的实现。
    public override void Speak()
    {
        Console.WriteLine("老虎吼叫");
    }
}

Animals animal = new Tiger();
animal.Speak(); // 实际调用 Tiger.Speak()
```

- 多态调用以对象的实际类型为准，而不是变量的静态类型。
- 变量类型为 `Animals` 时，若实际对象是 `Tiger`，就调用 `Tiger.Speak()`；若实际对象是 `Cat`，就调用 `Cat.Speak()`。
- 派生类未重写基类方法时，调用会继续使用基类中的实现。
- 多态与 `new` 隐藏不同：多态会建立运行时分派关系，而 `new` 主要根据变量的静态类型选择成员。

## 5.运算符重载

运算符重载允许为自定义类型定义运算符（如 `+`、`-`、`==` 和 `!=`）的含义，使类对象能够像基本类型一样参与运算。

重载运算符是类或结构体的静态方法，方法名以 `operator` 开头，且至少有一个参数的类型是当前类或结构体。

```csharp
public class Vector
{
    public int X { get; set; }
    public int Y { get; set; }

    public Vector(int x, int y)
    {
        X = x;
        Y = y;
    }

    public static Vector operator +(Vector left, Vector right)
    {
        return new Vector(left.X + right.X, left.Y + right.Y);
    }
}

Vector a = new Vector(1, 2);
Vector b = new Vector(3, 4);
Vector c = a + b;

Console.WriteLine($"({c.X}, {c.Y})"); // (4, 6)
```

- 运算符重载可以提高自定义类型的表达力，但应保持与运算符原有含义相符。
- 重载必须在当前类型中声明，不能为已有类型随意增加运算符重载。
- 二元运算符（如 `+`）通常接收两个参数，一元运算符（如 `-`）通常接收一个参数。
- `==` 和 `!=` 通常需要成对重载，并同时考虑重写 `Equals` 和 `GetHashCode`，避免比较行为不一致。
- 类型转换可以通过重载 `implicit` 或 `explicit` 实现；运算符重载应避免产生令人意外的隐式转换。

## 6.接口

接口用于声明一组类型应实现的成员约定，不保存实例状态，也不描述完整的对象实现。接口类型可以通过实现该接口的类或结构体使用。

```csharp
public interface IAnimal
{
    string Name { get; }
    void Speak();
}

public class Tiger : IAnimal
{
    public string Name { get; }

    public Tiger(string name)
    {
        Name = name;
    }

    public void Speak()
    {
        Console.WriteLine("老虎吼叫");
    }
}

IAnimal tiger = new Tiger("大王");
Console.WriteLine(tiger.Name);
tiger.Speak();
```

- 实现接口的类需要实现接口声明的成员；接口成员默认是公开的。
- 一个类只能直接继承一个类，但可以实现多个接口。
- 接口通常按能力或契约命名，C# 中常使用 `I` 前缀，如 `IAnimal`、`IDisposable`。
- 接口变量保存实现该接口的对象引用，可以通过接口只暴露约定的成员。
- 方法、属性、事件和索引器都可以声明在接口中。
- 新版 C# 支持接口成员提供默认实现，但应谨慎使用，通常用于兼容性扩展。

## 文件的读取与写入

C# 使用 `System.IO` 命名空间操作文件：

- `File.ReadAllText(path)`：一次读取文本文件的全部内容。
- `File.ReadAllLines(path)`：读取全部行，并返回字符串数组。
- `File.WriteAllText(path, content)`：复写文件；文件不存在时会创建，文件已存在时会清空后写入。
- `File.AppendAllText(path, content)`：追加内容；文件不存在时会创建，不会清空原内容。
- `File.Exists(path)`：检查文件是否存在。
- `using var reader = new StreamReader(path)`：逐行读取，适合处理较大的文本文件。
- `using var writer = new StreamWriter(path, append: true)`：逐步追加或复写文本，并支持编码和行处理。

```csharp
string path = "demo.txt";

if (File.Exists(path))
{
    string content = File.ReadAllText(path);
    Console.WriteLine(content);
}

File.WriteAllText(path, "初始内容\n");
File.AppendAllText(path, "追加内容\n");

string finalContent = File.ReadAllText(path);
Console.WriteLine(finalContent);
```

`WriteAllText` 是复写操作，第二次调用会替换之前的全部内容；`AppendAllText` 会保留原内容并在末尾继续写入。跨平台路径应使用 `Path.Combine` 拼接。