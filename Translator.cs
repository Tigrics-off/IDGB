namespace IDGB.Trans;

using IDGB.Debug;

public static class Transl
{
    public static void Translate(ref int ip, ref int ptr, string code, ref byte[] mem, int memSize, Random random)
    {
        char c = code[ip];
        switch (c)
        {
            case '>':
                ptr++;
                ptr = Math.Clamp(ptr, 0, memSize - 1);
                break;
            case '<':
                ptr--;
                ptr = Math.Clamp(ptr, 0, memSize - 1);
                break;
            case '+':
                mem[ptr]++;
                break;
            case '-':
                mem[ptr]--;
                break;
            case '*':
                mem[ptr] *= mem[ptr + 1];
                break;
            case '/':
                if (mem[ptr + 1] == 0) Logger.Error($"Zero div ({ip})");
                mem[ptr] /= mem[ptr + 1];
                break;
            case '|':
                mem[ptr] <<= mem[ptr + 1];
                break;
            case '@':
                mem[ptr] >>= mem[ptr + 1];
                break;
            case '%':
                mem[ptr] %= mem[ptr + 1];
                break;
            case '~':
                mem[ptr] = (byte)random.Next(0, 256);
                break;
            case '`':
                ip += mem[ptr];
                break;
            case '\'':
                ip -= mem[ptr];
                break;
            case '^':
                ptr++;
                mem[ptr] = mem[ptr - 1];
                break;
            case '{':
                ptr--;
                mem[ptr] = mem[ptr + 1];
                mem[ptr + 1] = 0;
                break;
            case '}':
                ptr++;
                mem[ptr] = mem[ptr - 1];
                mem[ptr - 1] = 0;
                break;
            case '=':
                (mem[ptr], mem[ptr + 1]) = (mem[ptr + 1], mem[ptr]);
                break;
            case '.':
                Console.Write((char)mem[ptr]);
                break;
            case ':':
                Console.Write(mem[ptr]);
                break;
            case ',':
                char inp = Console.ReadKey().KeyChar;
                mem[ptr] = (byte)inp;
                Console.WriteLine();
                break;
            case ';':
                string input = Console.ReadLine() ?? "1";
                byte.TryParse(input, out mem[ptr]);
                break;
            case '[':
                if (mem[ptr] == 0)
                {
                    int dep = 1;
                    while (dep > 0)
                    {
                        ip++;
                        if (code[ip] == '[') dep++;
                        else if (code[ip] == ']') dep--;
                    }
                }
                break;
            case ']':
                if (mem[ptr] != 0)
                {
                    int dep = 1;
                    while (dep > 0)
                    {
                        ip--;
                        if (code[ip] == '[') dep--;
                        else if (code[ip] == ']') dep++;
                    }
                }
                break;
            case '\\':
                if (code.IndexOf('\\', ip + 1) == -1)
                    Logger.Error($"Comment isn`t closed {ip}");

                ip = code.IndexOf('\\', ip + 1);
                break;
            case '(':
                if (mem[ptr] != 0)
                {
                    int dep = 1;
                    while (dep > 0 && ip + 1 < code.Length)
                    {
                        ip++;
                        if (code[ip] == '(') dep++;
                        else if (code[ip] == ')') dep--;
                    }
                }
                break;
            case ')':
                break;
            case '$':
                Logger.Stop(StopMode.Detailed, ptr, ip, ref mem);
                break;
            case '&':
                Logger.Stop(StopMode.FuckDetailed, ptr, ip, ref mem);
                break;
            case '!':
                Logger.Stop(StopMode.Boring, ptr, ip, ref mem);
                break;
            case '#':
                Logger.Stop(StopMode.Tired, ptr, ip, ref mem);
                break;
            case 'j':
                ptr = (ptr + mem[ptr]) % mem.Length;
                break;
            case 'b':
                ptr = (ptr - mem[ptr]) % mem.Length;
                break;
            case 'r':
                ptr = 0;
                break;
            case 'e':
                ptr = mem.Length - 1;
                break;
            case '?':
                mem[ptr] = (byte)ptr;
                break;
            case '_':
                mem[ptr] = 255;
                break;
            case '"':
                int oldPtr = ptr;
                ip++;
                int endIdx = code.IndexOf('"', ip);
                string msg = code[ip..endIdx];
                for (int i = 0; i < msg.Length; i++)
                {
                    char m = msg[i];
                    if (m == '\\' && i + 1 < msg.Length)
                    {
                        i++;
                        m = msg[i] switch
                        {
                            'n' => '\n',
                            't' => '\t',
                            'r' => '\r',
                            '\\' => '\\',
                            '"' => '"',
                            _ => msg[i]
                        };
                    }
                    mem[ptr] = (byte)m;
                    ptr++;
                }
                ptr = oldPtr;
                ip = code.IndexOf('"', ip);
                break;
        }
    }
}