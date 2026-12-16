# C# 多线程

## 1. 多线程与 Threading

### 生活类比
想象一家只有 1 个收银员的超市，前面排了 10 个顾客，其中第 2 个顾客要核对几百张优惠券（耗时很久）。如果只有一个收银员按顺序服务，后面的人就只能干等。多线程就像是开了多个收银台，让不同任务同时推进。

### 进程与线程
- **进程**：一个正在运行的程序（比如整个超市大楼，拥有独立的货架和收银系统）。
- **线程**：进程里实际干活的“员工”。一个进程默认有主线程；在桌面程序里，通常就是负责绘制界面、响应鼠标点击的 UI 线程。

### 为什么要多线程
- 提高 CPU 利用率。
- 让耗时操作不卡住界面。

### Threading（底层线程）
在 C# 中，`System.Threading.Thread` 是对操作系统线程的直接封装。你可以手动创建线程、设置优先级、启动它。但直接用 `Thread` 就像自己雇人、自己分配工位：线程创建和销毁有开销，线程多了还会频繁切换上下文，管理起来偏重。

## 2. Task、async 和 await

现代 C# 更推荐用 `Task`（任务）配合 `async` / `await`，而不是到处手写 `new Thread(...)`。

### 概念区分
- **Task（异步任务）**：表示“一个未来会完成的工作单元”，可以没有返回值（`Task`），也可以有返回值（`Task<T>`）。它底层通常由 .NET 线程池（`ThreadPool`）复用线程来执行，比频繁新建 `Thread` 更轻量、高效。
- **async**：修饰方法的关键字，告诉编译器“这个方法里面可以使用 `await`”，并允许方法返回 `Task` 或 `Task<T>`。注意：`async` 本身不会自动把同步代码变成多线程运行。
- **await**：放在 `Task` 前面，表示“等这个任务完成，但别把当前线程堵死”。在桌面端 UI 线程遇到 `await` 时，它会把后续代码打包成续延，把 UI 线程释放回去继续响应点击、滚动；等后台任务完成后，再回到合适的上下文继续往下执行。

### 常见使用方式与场景
- **I/O 密集型操作（最推荐 async/await）**：读文件、调接口、查数据库。等待网络或磁盘响应时，不需要占用线程苦等，适合用 `async` / `await`。
- **CPU 密集型计算**：加密解密、大数组排序、图像处理、复杂计算。通常用 `Task.Run(() => { ... })` 把计算丢到后台线程池执行，避免卡住 UI。
- **并行等待多个任务**：`await Task.WhenAll(task1, task2)` 同时发起多个任务并等全部完成。

## 3. 通俗例子：煮咖啡与烤吐司

- **同步阻塞（1 个人干到底）**：把面包放进烤面包机，站着死等 2 分钟烤好，再开始接咖啡、磨豆。全程只能干一件事。
- **Task + async / await（聪明的一心多用）**：按下烤面包机按钮后，不用干站着，转身去接咖啡；等烤面包机“叮”一声（任务完成），再回来拿面包。期间人没有被浪费。

## 4. .NET 桌面端开发案例：UI 线程与数据处理线程

假设你在做一个 WPF 或 WinForms 桌面工具，有一个“导入并清洗 10 万条销售数据”的按钮。

### 反面教材：直接在 UI 线程做重活（界面假死）
```csharp
private void btnImport_Click(object sender, RoutedEventArgs e)
{
    lblStatus.Text = "正在处理数据...";

    // 错误：直接在 UI 线程做耗时 CPU 计算 + 同步读文件
    // 结果：窗口卡死、无法拖动、按钮点不动，甚至弹出“无响应”
    var cleanData = HeavyProcessData("sales_100k.csv");

    lblStatus.Text = $"处理完成，共 {cleanData.Count} 条";
}
```

### 正确做法：UI 线程调度 + 后台 Task 处理 + await 回到 UI 更新
```csharp
private async void btnImport_Click(object sender, RoutedEventArgs e)
{
    btnImport.IsEnabled = false;
    progressBar.IsIndeterminate = true;
    lblStatus.Text = "正在后台清洗数据，请稍候...";

    try
    {
        // 1. 将耗时的 CPU 数据处理放到后台线程池线程执行，不阻塞 UI 线程
        List<SalesRecord> cleanData = await Task.Run(() => HeavyProcessData("sales_100k.csv"));

        // 2. await 完成后，通常会自动回到 UI 线程，安全更新界面控件
        dataGrid.ItemsSource = cleanData;
        lblStatus.Text = $"处理完成，有效数据 {cleanData.Count} 条";
    }
    catch (Exception ex)
    {
        lblStatus.Text = $"处理失败：{ex.Message}";
    }
    finally
    {
        progressBar.IsIndeterminate = false;
        btnImport.IsEnabled = true;
    }
}

private List<SalesRecord> HeavyProcessData(string filePath)
{
    // 模拟读取大文件、去重、校验、转换（CPU/磁盘耗时操作）
    Thread.Sleep(3000); // 仅作耗时占位示例
    return new List<SalesRecord>();
}
```

### 桌面端开发的 3 个关键细节
1. **不能在后台线程直接改 UI 控件**：桌面框架的 UI 控件大多归属创建它的 UI 线程。在 `Task.Run` 内部直接写 `lblStatus.Text = "..."` 容易抛跨线程访问异常；`await Task.Run(...)` 结束后回到 UI 线程再改控件最安全。
2. **进度条更新用 `IProgress<T>`**：如果后台处理要花 10 秒并实时更新进度百分比，可以在 UI 线程创建 `var progress = new Progress<int>(p => progressBar.Value = p);`，传给后台方法调用 `progress.Report(percent)`。
3. **支持取消操作（CancellationToken）**：桌面端数据处理最好加上 `CancellationTokenSource`，让用户在处理中途点击“取消”时能优雅停止任务。

## 5. 异步任务的取消与中断

### 优先使用协作式取消

`Task` 通常不能被外部强制杀掉。推荐使用 `CancellationTokenSource` 发出取消请求，并把它的 `CancellationToken` 传给任务。任务需要定期检查令牌，或调用支持令牌的异步 API，并在收到取消请求后自行停止。这种方式称为**协作式取消**；调用 `Cancel()` 只是发出请求，并不代表任务已经结束。

```csharp
private CancellationTokenSource? _importCts;

private async void btnImport_Click(object sender, RoutedEventArgs e)
{
    _importCts = new CancellationTokenSource();
    btnImport.IsEnabled = false;
    btnCancel.IsEnabled = true;

    try
    {
        var records = await Task.Run(
            () => ProcessRecords(_importCts.Token), _importCts.Token);

        dataGrid.ItemsSource = records;
        lblStatus.Text = $"处理完成，共 {records.Count} 条";
    }
    catch (OperationCanceledException) when (_importCts.IsCancellationRequested)
    {
        lblStatus.Text = "已取消处理";
    }
    catch (Exception ex)
    {
        lblStatus.Text = $"处理失败：{ex.Message}";
    }
    finally
    {
        _importCts.Dispose();
        _importCts = null;
        btnImport.IsEnabled = true;
        btnCancel.IsEnabled = false;
    }
}

private void btnCancel_Click(object sender, RoutedEventArgs e)
{
    _importCts?.Cancel();
}

private List<SalesRecord> ProcessRecords(CancellationToken cancellationToken)
{
    var records = new List<SalesRecord>();

    foreach (var row in ReadRows())
    {
        cancellationToken.ThrowIfCancellationRequested();
        records.Add(ConvertRow(row));
    }

    return records;
}
```

`Task.Run` 的令牌参数可以在任务开始前取消排队中的工作；任务一旦开始，仍需要像 `ProcessRecords` 这样主动检查令牌。对于文件、网络、数据库等支持令牌的异步 API，应优先直接传入令牌，例如 `await stream.ReadAsync(buffer, cancellationToken)`，不要为了“异步”而把本身已异步的 I/O 再包进 `Task.Run`。

### 取消请求不等于线程中断

- **取消 `Task`**：通过 `CancellationToken` 通知任务尽快停止。任务可以在合适的位置检查令牌、完成清理并退出，调用方通过 `await` 观察取消结果，通常会收到 `OperationCanceledException`（或其派生类型 `TaskCanceledException`）。
- **中断 `Thread`**：`Thread.Interrupt()` 只会在目标线程处于 `WaitSleepJoin` 等阻塞等待状态时使其抛出 `ThreadInterruptedException`；线程若正在运行普通计算，不会因此立即停止。它针对手动管理的 `Thread`，不是取消 `Task` 的常规手段。
- 不要尝试用强制终止线程的方式取消工作：线程可能正持有锁或正在修改共享数据，强行停止会导致资源和状态不一致。应设计可检查取消令牌的任务，并确保取消后释放资源。
