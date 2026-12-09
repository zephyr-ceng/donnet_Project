# C# 基础语法速览

面向有 C、Python 基础的读者。C# 与它们一样有变量、条件、循环、函数和数组；下面重点介绍 C# 中常见的类、访问修饰符、属性、构造函数和参数传递等写法。

## 1. 程序结构与命名空间

```csharp
namespace ConsoleApp1;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Hello, C#");
    }
}
```

- `namespace` 用于组织类型，类似 Java 的 package；同一命名空间中的类型可以直接互相使用。
- `Main` 是传统控制台程序的入口。`static` 表示它属于类型本身，不需要先创建 `Program` 对象。
- C# 语句通常以分号 `;` 结束，代码块用 `{}`，与 C 类似。
- `Console.WriteLine()` 将内容输出到控制台并换行；`Console.ReadLine()` 读取一整行输入，返回字符串。输入可能为空值（例如输入流结束时），需要时可检查 `null`：

```csharp
Console.Write("请输入姓名：");
string? name = Console.ReadLine();
Console.WriteLine($"你好，{name ?? "访客"}");
```

## 2. 类型、变量与字符串

```csharp
int count = 3;
double price = 2.5;
string name = "Ada";
bool enabled = true;
var total = count + 2; // 编译器推断为 int，仍是静态类型

Console.WriteLine($"{name}: {total}"); // 字符串插值

const int MaxCount = 100;             // 编译期常量
decimal amount = 19.99m;              // decimal 字面量用 m 后缀
dynamic value = "可以在运行时改变类型";
value = 42;

string? optionalName = null;          // 可空引用类型（需启用可空引用类型分析）
```

基本类型写法与 C 相近。与 Python 不同，C# 是静态类型语言：变量的类型在编译时确定；`var` 只是让编译器推断类型，并非动态类型。
- `const` 声明必须在编译期确定的常量，声明时必须初始化，之后不能修改。
- `dynamic` 将成员检查推迟到运行时；若运行时找不到对应成员，会抛出异常。它不同于 `var`：`var` 推断后仍是固定类型。
- `decimal` 适合金额等需要十进制精度的计算；相比 `float` / `double`，它通常更适合财务数值，但运算范围和性能特征不同。数字字面量需加 `m` 或 `M` 后缀。
- 可空引用类型分析启用时，`string?` 表示允许为 `null`，`string` 表示预期不为 `null`。`?` 是编译器的静态分析标注，不会改变引用类型本身；给非空 `string` 赋 `null` 通常会产生警告。

## 3. 结构体、枚举与元组（对比 C）

### 结构体 `struct`

```csharp
public struct Point
{
    public int X;
    public int Y;
}

Point point = new Point { X = 3, Y = 4 };
```

C# 的 `struct` 是值类型，赋值通常会复制其值；可以包含字段、属性和方法。C 中的 `struct` 也用于组合字段，但在 C# 中通常不需要 `typedef`，类型名可直接使用。需要表达具有对象身份、继承层次或较大可变状态的数据时，通常考虑 `class`。

### 枚举 `enum`

```csharp
enum Direction
{
    North,
    South,
    East,
    West
}

Direction direction = Direction.North;
```

枚举成员默认从 `0` 开始递增，也可以显式指定底层整数值。和 C 的枚举相比，C# 枚举是独立的类型，通常使用 `Direction.North` 这样的限定名称；需要转成整数时应显式转换。

### 元组

```csharp
(int width, int height) size = (20, 30);
Console.WriteLine(size.width);

var (x, y) = (3, 4); // 解构元组

var result = (Name: "小李", Score: 95); // 元组
Console.WriteLine($"{result.Name}: {result.Score}");
```

元组可在不专门声明类型的情况下组合多个值，元素可命名，也可解构。上面的 `size` 显式写出元素类型和名称；`result` 使用 `var` 由编译器推断类型，并通过 `Name`、`Score` 访问已命名的元素。C 没有内建的通用元组语法，通常需要定义 `struct` 或通过多个参数传值。

## 4. 类、字段和访问修饰符

```csharp
public class Graphics
{
    private int _perimeter = 50; // 仅类内部可访问
    public int Width = 10;       // 可从其他代码访问
}

var graphics = new Graphics();
Console.WriteLine(graphics.Width);
```

- `class` 声明类；用 `new` 创建类的实例，变量保存对象引用。
- `public` 表示可从外部访问；`private` 表示仅在声明它的类型内部访问。类中的字段、方法等成员若未写访问修饰符，通常默认为 `private`。
- 常见命名习惯：公开类型和成员用 `PascalCase`（如 `Graphics`、`Width`），私有字段常用 `_camelCase`（如 `_perimeter`）。这是约定，不是语法要求。

## 5. 属性与方法

属性通常用于封装数据；与直接公开字段相比，可以控制读写：

```csharp
public class Square
{
    public int Width { get; set; }
    public int Height { get; private set; }

    public int Area()
    {
        return Width * Height;
    }
}
```

- `get` 读取属性，`set` 设置属性；`private set` 表示只有类内部可以修改。
- 方法的声明需要写明返回类型；没有返回值时写 `void`。

## 6. 构造函数

构造函数在创建对象时运行，名称必须与类名相同，且不写返回类型：

```csharp
public class Square
{
    public int Width { get; }
    public int Height { get; }

    public Square(int width, int height)
    {
        Width = width;
        Height = height;
    }
}

var square = new Square(20, 30);
```

`Square(...)` 是构造函数调用；`width`、`height` 是传入的参数。若没有声明任何构造函数，编译器通常会提供无参数构造函数；自己声明构造函数后，不会再自动提供无参数版本。

## 7. XML 文档注释

普通注释 `//` 或 `/* ... */` 给阅读代码的人看；要让 IDE 在调用提示和快速文档中展示方法说明，应使用 `///` XML 文档注释：

```csharp
/// <summary>计算两个整数的和。</summary>
/// <param name="a">第一个整数。</param>
/// <param name="b">第二个整数。</param>
/// <returns>两个整数的和。</returns>
public int Sum(int a, int b)
{
    return a + b;
}
```

在方法调用处，IDE 可以显示 `<summary>` 和参数说明。参数名必须与方法签名中的名称一致。

## 8. 数组与循环

```csharp
int[] numbers = { 1, 2, 3 };

foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

数组声明写成 `类型[]`。`foreach` 依次访问集合中的元素，适合只读取每个元素的场景；需要索引时可用传统 `for` 循环。

## 9. `ref` 与 `out` 参数

普通参数默认按值传递：方法拿到参数值的副本。`ref` 和 `out` 可让方法通过参数把值传回调用处。

```csharp
static void SetValues(ref int existing, out int created)
{
    existing = 100;
    created = 200; // out 参数必须在方法返回前赋值
}

int a = 1; // ref 参数调用前必须初始化
int b;
SetValues(ref a, out b); // 调用处也必须写 ref / out
Console.WriteLine($"{a}, {b}"); // 100, 200
```

- `ref`：调用前必须初始化；方法可以读取并修改它。
- `out`：调用前不必初始化；方法必须在返回前给它赋值，赋值前不能读取。
- `ref` / `out` 也必须出现在方法参数声明和调用位置，不能只写在其中一边。

## 10. `static` 与实例成员

```csharp
public class Calculator
{
    public static int Add(int a, int b) => a + b;
    public int Multiply(int a, int b) => a * b;
}

int sum = Calculator.Add(2, 3);        // static：通过类型名调用
var calculator = new Calculator();
int product = calculator.Multiply(2, 3); // 实例方法：通过对象调用
```

`static` 成员属于类型；非 `static` 成员属于对象实例。不要通过对象实例调用静态成员。

## 11. 异常处理与资源释放

使用 `try` / `catch` 处理可能发生的异常；`finally` 无论是否发生异常都会执行，适合放置必须完成的清理操作：

```csharp
try
{
    int number = int.Parse("123");
    Console.WriteLine(number);
}
catch (FormatException exception)
{
    Console.WriteLine($"输入格式不正确：{exception.Message}");
}
finally
{
    Console.WriteLine("操作结束");
}
```

文件、流等资源通常实现 `IDisposable`。用 `using` 语句可在离开作用域时自动调用 `Dispose()`，即使中途发生异常也会释放资源：

```csharp
using (var reader = new StreamReader("data.txt"))
{
    string? content = reader.ReadLine();
    Console.WriteLine(content);
}

// 现代 C# 也支持 using 声明：资源在当前作用域结束时释放。
using var anotherReader = new StreamReader("data.txt");
```

`using` 释放的是实现 `IDisposable` 的资源，不是手动释放普通托管对象的内存；托管内存由垃圾回收器管理。与 C 中常见的 `free()` / `fclose()` 相比，C# 的 `using` 会自动保证资源清理，避免遗漏释放。

## 12. 预处理指令

预处理指令以 `#` 开头，在编译前处理源代码。常见指令用于条件编译、禁用警告和组织代码：

```csharp
#if DEBUG
Console.WriteLine("调试模式");
#elif RELEASE
Console.WriteLine("发布模式");
#else
Console.WriteLine("其他模式");
#endif

#warning 这是编译器警告
#pragma warning disable CS8602
// 使用可能产生警告的代码
#pragma warning restore CS8602
```

- `#if`、`#elif`、`#else` 和 `#endif` 可根据编译符号决定保留哪些代码。
- `#define` 和 `#undef` 用于定义或取消编译符号；通常更常由项目配置控制。
- `#warning` 和 `#error` 分别生成编译警告或编译错误。
- `#region` 和 `#endregion` 用于编辑器折叠代码，不改变编译结果。
- `#nullable` 可以控制指定区域的可空引用类型分析。
- `#pragma` 用于定向控制编译器警告或其他编译行为。

预处理指令不替代运行时的 `if` 判断：它在编译阶段决定哪些代码参与编译。

## 13. 命名空间

命名空间用于组织和限定类型名称，避免多个库中的同名类型发生冲突：

```csharp
namespace MyApp.Models
{
    public class User
    {
        public string Name { get; set; } = "";
    }
}

namespace MyApp
{
    using Models;

    public class Program
    {
        public static void Main()
        {
            var user = new Models.User { Name = "Ada" };
            Console.WriteLine(user.Name);
        }
    }
}
```

- 完整限定名可写成 `MyApp.Models.User`。
- 文件作用域命名空间使用 `namespace MyApp.Models;`，更适合整个文件只属于一个命名空间的场景。
- `using` 可以在当前文件中引入命名空间或类型，方便使用其中的成员。
- 不同命名空间中允许存在相同名称的类型。
- 类型在引用时通常应提供完整限定名，或通过 `using` 引入其命名空间。
