# C# 高级语法速览

## 1.属性

属性使用 `get` 和 `set` 封装字段，可在读取或赋值时进行校验：

```csharp
public class Person
{
    private int _age;

    public int Age
    {
        get => _age;
        set => _age = value >= 0 ? value : 0;
    }

    public string Name { get; init; } = "";
}
```

- `get` 控制读取，`set` 控制修改。
- `init` 只允许在对象初始化阶段赋值。
- 自动属性可直接使用 `{ get; set; }`。
- 属性对外表现为数据成员，但底层可以执行逻辑。


## 2.委托

委托是方法类型，可以保存一个或多个符合签名的方法：

```csharp
delegate int Calculator(int x, int y);   // 委托方法

int Add(int x, int y) => x + y; // 普通方法

Calculator operation = Add; // 方法复制给变量
Console.WriteLine(operation(3, 4));

// 委托的多注册
delegate int Weituo(int a, int b);
int Subtract(int a,int b) => a - b;
int Ride(int a, int b) => a * b;

Weituo handler = Subtract; // 初始化委托
handler += Ride; // 追加注册委托，实际执行顺序是按照注册顺序进行的

Console.WriteLine(handler(10, 5)); // 50,当委托返回值不为 void 时，执行多个方法，最终只保留最后一个方法的返回值。

// 委托的多播，表示为多个委托之间的运算

```

C# 提供常用内置委托：

- `Action<T>`：没有返回值的方法。
- `Func<T, TResult>`：有返回值的方法。
- `Predicate<T>`：返回布尔值的方法。

```csharp
Action<string> print = Console.WriteLine;
Func<int, int, int> multiply = (a, b) => a * b;
Predicate<int> isPositive = value => value > 0;
```

委托可以绑定多个方法，调用时按注册顺序执行；这也是事件机制的基础。

## 3.匿名方法

匿名方法是没有独立方法名、直接作为委托或 Lambda 使用的代码：

```csharp
// 委托写法
Func<int, int, int> add = delegate (int a, int b)
{
    return a + b;
};

Func<int, int, int> subtract = (a, b) => a - b; // lambda 使用
```

匿名方法使用 `delegate` 关键字；Lambda 语法 `(参数) => 表达式或代码块` 更简洁。现代 C# 通常优先使用 Lambda。

匿名方法可以捕获外部变量，这称为闭包：

```csharp
int offset = 10;
Func<int, int> addOffset = value => value + offset;
Console.WriteLine(addOffset(5)); // 15
```

## 7.事件

事件用于发布者通知多个订阅者，订阅者通过委托注册处理方法：

```csharp
namespace donnet_base;

public sealed class EventDemo
{
    public delegate void EventHandler(); // 定义 EventHandler 委托,无参
    public event EventHandler? SomethingHappened; // 声明 SomethingHappend 事件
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

```

- `+=` 订阅事件，`-=` 取消订阅。
- `event` 限制外部代码只能订阅或取消订阅，不能直接触发或清空事件。
- 发布者通常通过 `Invoke()` 或方法调用触发事件。
- UI、定时器、数据变化通知等场景经常使用事件。

带参数的事件通常使用 `EventHandler<TEventArgs>`：第一个参数 `sender` 表示事件发送者，第二个参数携带事件数据。没有额外数据时可使用 `EventHandler` 和 `EventArgs.Empty`：

```csharp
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
```

`this` 指当前执行 `SetTemperature` 方法的 `TemperatureSensor` 实例。上例中调用 `sensor.SetTemperature(25)`，因此 `this` 就是 `sensor`；订阅者收到的 `sender` 也是这个实例。若在按钮自身的方法中触发事件，`this` 同样指该按钮。

## 4.索引器

索引器允许使用对象名加中括号按索引访问对象内部数据：

```csharp
using System;
using System.Collections.Generic;

namespace ConsoleApp1;

/// <summary>
/// 使用索引器封装列表，让调用方通过方括号读写元素。
/// </summary>
public class NameList
{
    private readonly List<string> _names = new();

    /// <summary>
    /// 索引器通过 this 和参数定义；get 读取元素，set 写入元素。
    /// </summary>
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

/// <summary>
/// 索引器使用示例。
/// </summary>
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


```

```csharp
public class Scores
{
    private readonly Dictionary<string, int> _values = new();

    public int this[string name]
    {
        get => _values[name];
        set => _values[name] = value;
    }
}

var scores = new Scores();
scores["Ada"] = 95;
Console.WriteLine(scores["Ada"]);
```

索引器的参数不一定是整数，也可以是字符串或其他类型。一个类可以定义多个参数或类型不同的重载索引器。


## 5.特性

特性（Attribute）用于给类型、方法或参数附加元数据。特性名通常以 `Attribute` 结尾，使用时可以省略后缀：

```csharp
[Obsolete("请改用 NewMethod")]
public void OldMethod()
{
}

[Serializable]
public class Data
{
    public int Id { get; set; }
}
```

常见特性的作用包括标记过时代码、序列化、映射配置和指定验证规则。通过反射可以读取特性及其参数。

自定义特性需要继承 `System.Attribute`：

```csharp
public sealed class AuthorAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

[Author("Copilot")]
public class Document
{
}
```

## 6.反射

反射可以在运行时检查类型及其成员，例如方法、属性、字段、特性和构造函数：

```csharp
Type type = typeof(Person);

foreach (var property in type.GetProperties())
{
    Console.WriteLine(property.Name);
}

var person = Activator.CreateInstance<Person>();
PropertyInfo? age = type.GetProperty("Age");
age?.SetValue(person, 20);
```

- `typeof(T)` 获取编译时已知类型的 `Type`。
- `object.GetType()` 获取运行时实际类型。
- `GetMethods()`、`GetProperties()` 和 `GetFields()` 可查询成员。
- `Invoke()` 可以动态调用方法，但相对静态调用会增加复杂度和性能开销。





## 8.集合

集合用于保存和管理多个对象，常见类型包括：

```csharp
var list = new List<int> { 1, 2, 3 };
list.Add(4);
list.Remove(2);

var dictionary = new Dictionary<string, int>
{
    ["Ada"] = 95
};
Console.WriteLine(dictionary["Ada"]);

var set = new HashSet<int> { 1, 2, 2 };
var queue = new Queue<string>();
var stack = new Stack<string>();
```

- `List<T>`：可动态扩容的有序序列。
- `Dictionary<TKey, TValue>`：通过键快速查找值。
- `HashSet<T>`：保存不重复元素。
- `Queue<T>`：先进先出。
- `Stack<T>`：后进先出。
- 数组固定长度；集合可以根据元素数量动态调整。

集合应放在 `System.Collections.Generic` 命名空间中。

## 9.泛型

泛型允许在定义类型或方法时使用类型参数，从而复用代码并保留编译时类型检查：

```csharp
public class Box<T>
{
    public T? Value { get; set; }
}

public static T GetFirst<T>(IEnumerable<T> values)
{
    return values.First();
}

var intBox = new Box<int> { Value = 10 };
var stringBox = new Box<string> { Value = "Hello" };
int first = GetFirst(new[] { 1, 2, 3 });
```

泛型约束可以限制可使用的类型：

```csharp
public class Repository<T> where T : class
{
}

public void Print<T>(T value) where T : struct
{
    Console.WriteLine(value);
}
```

- `where T : class`：要求为引用类型。
- `where T : struct`：要求为值类型。
- `where T : new()`：要求具有无参构造函数。
- 泛型接口和泛型委托可以提高代码复用性，并减少装箱和类型转换。