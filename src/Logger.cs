namespace IDGB.src;

public enum StopMode
{
    Detailed,
    FuckDetailed,
    Boring,
    Tired,
}
public enum Errors
{
    ZeroDiv,
    Comment,
    OutOfBnd,
    FastTooBig,
    IsNotNum,
    FileNotFound,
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
    public static void Stop(StopMode mode, int ptr, int ip, byte[] mem)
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
    public static void Error(Errors err, int ip)
    {
        string message = err switch
        {
            Errors.ZeroDiv      => "You can't divide by zero; go study some math, motherfucker",
            Errors.Comment      => "Comment isn`t closed, all the code goes to waste, when set against your life",
            Errors.OutOfBnd     => "A way to avoid leaving the country—for a brainless fuckwit like you",
            Errors.FastTooBig   => "And where exactly was your perfect brain planning to stuff all that data?",
            Errors.FileNotFound => "Damn, are you so out of it that you can't even specify a file? \"--file=<your shitty code>\" — it's not that hard.",
            Errors.IsNotNum     => "For fuck's sake, when are you going to get yourself a proper brain and start reading the documentation? This is for numbers—like your mom's weight, for instance—though even a single byte wouldn't be enough for that.",

            _ => "Undefined err",
        };
        int code = err switch
        { 
            Errors.ZeroDiv      => 0264,
            Errors.Comment      => 0313,
            Errors.OutOfBnd     => 1562,
            Errors.FastTooBig   => 6202,
            Errors.FileNotFound => 6146,
            Errors.IsNotNum     => 9214,

            _ => -1
        };
        Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Fuck you - {err.ToString()}] {message} ({ip})");
        Console.ResetColor();
        Environment.Exit(code);
    }
}
