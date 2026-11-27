class Program
{
    private static readonly object ConsoleLock = new();

    static async Task<int> printC(ConsoleColor color, int start, int end)
    {
        for (int number = start; number <= end; number++)
        {
            PrintNumber(color, number);
            await Task.Delay(50);
        }

        return end - start;
    }

    static void PrintWithThread(ConsoleColor color, int start, int end)
    {
        for (int number = start; number <= end; number++)
        {
            PrintNumber(color, number);
            Thread.Sleep(50);
        }
    }

    static void PrintNumber(ConsoleColor color, int number)
    {
        lock (ConsoleLock)
        {
            Console.ForegroundColor = color;
            Console.Write(number + " ");
            Console.ResetColor();
        }
    }

    static async Task Main()
    {
        Console.WriteLine("Async tasks");
        Task<int> firstTask = printC(ConsoleColor.Green, 1, 10);
        Task<int> secondTask = printC(ConsoleColor.Cyan, 11, 20);
        await Task.WhenAll(firstTask, secondTask);

        Console.WriteLine();
        Console.WriteLine("Threads");
        Thread firstThread = new(() => PrintWithThread(ConsoleColor.Green, 1, 10));
        Thread secondThread = new(() => PrintWithThread(ConsoleColor.Cyan, 11, 20));
        firstThread.Start();
        secondThread.Start();
        firstThread.Join();
        secondThread.Join();
        Console.WriteLine();
    }
}
