namespace IDGB.Debug;

public enum StopMode
{
    Detailed,
    FuckDetailed,
    Boring,
    Tired,
}
public static class Logger
{
    public static void Log(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        {
            Console.WriteLine($"[u are gay :)] {message}");
        }
        Console.ResetColor();
    }
    public static void Stop(StopMode mode, int ptr, int ip, ref byte[] mem)
    {
        switch (mode)
        {
            case StopMode.Detailed:
                Console.ForegroundColor = ConsoleColor.Yellow;
                {
                    Console.WriteLine($"\n[Det stop] ip: {ip}, ptr: {ptr}, currect cell: {mem[ptr]}");
                }
                Console.ResetColor();
                Environment.Exit(1);
                break;
            case StopMode.FuckDetailed:
                Console.ForegroundColor = ConsoleColor.Magenta;

                Console.WriteLine($"\n[Fuck Det stop] ip: {ip}, ptr: {ptr}");

                for (int i = 0; i < mem.Length; i++)
                {
                    Console.ForegroundColor = i == ptr ? ConsoleColor.Green : ConsoleColor.White;
                    Console.Write(i == ptr ? $"[{mem[i]}]" : $"{mem[i]}");
                    Console.Write(' ');
                }
                Console.ResetColor();
                Environment.Exit(1);
                break;
            case StopMode.Boring:
                Environment.Exit(0);
                break;
            case StopMode.Tired:
                Array.Clear(mem, 0, mem.Length);
                break;
        }
        Console.ResetColor();
    }
    public static void Error(string message, int code = 1)
    {
        Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Fuck you] {message}");
        Console.ResetColor();
        Environment.Exit(code);
    }
}
