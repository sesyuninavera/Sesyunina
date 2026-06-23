class Program
{
    static void Main()
    {
        CancellationTokenSource cts = new CancellationTokenSource();
        Task.Run(() => WorkerLoop(cts.Token));
        Console.WriteLine("Нажмите Enter, чтобы остановить...");
        Console.ReadLine();
        cts.Cancel();
        Console.WriteLine("Программа завершена.");
        Console.ReadLine();
    }
    static void WorkerLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            Console.WriteLine($"Время: {DateTime.Now:HH:mm:ss}");
            Thread.Sleep(1000);
        }
    }
}