namespace IDGB.src;

class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        int memSize = 256;
        string fileName = "";

        foreach (var arg in args)
        {
            if (arg.StartsWith("--mem="))
                int.TryParse(arg.Split('=')[1], out memSize);
            if (arg.StartsWith("--file="))
                fileName = arg.Split("=")[1];
        }
        byte[] mem = new byte[memSize];
        int ptr = 0, ip = 0;
        int[] slots = new int[9];
        Array.Fill(slots, -1);

        if (string.IsNullOrEmpty(fileName))
            Logger.Error(Errors.FileNotFound, 0);

        string code = File.ReadAllText(fileName);
        for (; ip < code.Length; ip++)
        {
            Transl.Translate(ref ip, ref ptr, code, ref mem, memSize, ref slots, random);
        }
    }
}
