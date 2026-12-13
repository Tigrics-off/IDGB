namespace IDGB.src;

public static class Transl
{
    public static void Translate(ref int ip, ref int ptr, string code, ref byte[] mem, int memSize, ref int[] slots, Random random)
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
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                mem[ptr] *= mem[ptr + 1];
                break;
            case '/':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                if (mem[ptr + 1] == 0)
                    Logger.Error(Errors.ZeroDiv, ip);
                mem[ptr] /= mem[ptr + 1];
                break;
            case '|':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                mem[ptr] <<= mem[ptr + 1];
                break;
            case '@':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                mem[ptr] >>= mem[ptr + 1];
                break;
            case '%':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                mem[ptr] %= mem[ptr + 1];
                break;
            case 'x':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                mem[ptr] ^= mem[ptr + 1];
                break;
            case 'P':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                mem[ptr] += mem[ptr + 1];
                break;
            case 'M':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                mem[ptr] -= mem[ptr + 1];
                break;
            case '~':
                mem[ptr] = (byte)random.Next(0, 256);
                break;
            case 'w':
                ip += mem[ptr];
                break;
            case 'q':
                ip -= mem[ptr];
                break;
            case '^':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                ptr++;
                mem[ptr] = mem[ptr - 1];
                break;
            case '{':
                if (ptr == 0)
                    Logger.Error(Errors.OutOfBnd, ip);
                ptr--;
                mem[ptr] = mem[ptr + 1];
                mem[ptr + 1] = 0;
                break;
            case '}':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
                ptr++;
                mem[ptr] = mem[ptr - 1];
                mem[ptr - 1] = 0;
                break;
            case '=':
                if (ptr == mem.Length - 1)
                    Logger.Error(Errors.OutOfBnd, ip);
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
                    Logger.Error(Errors.Comment, ip);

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
                Logger.Stop(StopMode.Detailed, ptr, ip, mem);
                break;
            case '&':
                Logger.Stop(StopMode.FuckDetailed, ptr, ip, mem);
                break;
            case '!':
                Logger.Stop(StopMode.Boring, ptr, ip, mem);
                break;
            case '#':
                Logger.Stop(StopMode.Tired, ptr, ip, mem);
                break;
            case 'c':
                Console.Clear();
                break;
            case 'd':
                for (int i = 0; i <= ptr; i++)
                {
                    Console.Write((char)mem[i]);
                }
                break;
            case 's':
            {
                int i = 0;
                for (; i < slots.Length; i++)
                {
                    if (slots[i] == -1)
                    {
                        slots[i] = ptr;
                        break;
                    }
                }
                if (i == slots.Length)
                {
                    Logger.Log("All ptr slot is busy. Clear they, dumb");
                }
                break;
            }
            case '0':
                Array.Fill(slots, -1);
                break;
            case '1' or '2' or '3' or '4' or '5' or '6' or '7' or '8' or '9':
            {
                int n_ptr = slots[int.Parse($"{c}") - 1];
                if (n_ptr == -1)
                {
                    Logger.Log("L-L-L-Listen, honey—look, the slot is empty. AT LEAST RECORD SOMETHING IN IT, YOU FUCKING MORON.");
                    break;
                }
                ptr = n_ptr;
                break;
            }
            case 'j':
                ptr = (ptr + mem[ptr]) % mem.Length;
                break;
            case 'b':
                ptr = ((ptr - mem[ptr]) % mem.Length + mem.Length) % mem.Length;
                break;
            case 'r':
                ptr = 0;
                break;
            case 'e':
                ptr = mem.Length - 1;
                break;
            case 'k':
                Console.ReadKey();
                break;
            case '?':
                mem[ptr] = (byte)ptr;
                break;
            case '_':
                mem[ptr] = 255;
                break;
            case '"':
            {
                int oldPtr = ptr;
                ip++;
                int endIdx = code.IndexOf('"', ip);
                string msg = code[ip..endIdx];
                if (msg.Length > mem.Length - ptr)
                    Logger.Error(Errors.FastTooBig, ip);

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
            case '\'':
            {
                int oldPtr = ptr;
                ip++;
                int endIdx = code.IndexOf('\'', ip);
                string msg = code[ip..endIdx];
                string[] nums = msg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                
                if (nums.Length > mem.Length - ptr)
                    Logger.Error(Errors.FastTooBig, ip);
                
                foreach (string num in nums)
                {
                    if (!byte.TryParse(num, out byte numByte))
                        Logger.Error(Errors.IsNotNum, ip);
                    mem[ptr] = numByte;
                    ptr++;
                }
                ptr = oldPtr;
                ip = endIdx;
                break;
            }
        }
    }
}