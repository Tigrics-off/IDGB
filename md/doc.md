# IDGB Documentation
### [<- back](../readme.md)
## What’s the point?
A number of memory cells are created (256 by default), along with a pointer to one of them (starting at zero). The pointer can be moved left or right, and the cell it points to can be manipulated. This is done using single-character commands as well as two-character constructs (consisting of an opening and a closing character).
## Command
| Name      | Symbol | Disciription                                                  |             Pseudocode              |
| --------- | :----: | ------------------------------------------------------------- | :---------------------------------: |
| RightPtr  |   >    | Move pointer to the right                                     |               `ptr++`               |
| LeftPtr   |   <    | Move pointer to the left                                      |               `ptr--`               |
| IncCeil   |   +    | Increment current cell                                        |            `mem[ptr]++`             |
| DecCeil   |   -    | Decrement current ceil                                        |            `mem[ptr]--`             |
| MlpCeil   |   *    | Multiplies the current cell by the next one                   |      `mem[ptr] *= mem[ptr+1]`       |
| DivCeil   |   /    | Divides the current cell by the next one with zero protection |      `mem[ptr] /= mem[ptr+1]`       |
| BitLeft   |   \|   | bitwise left shift ($ceil \cdot 2^n$)                         |      `mem[ptr] <<= mem[ptr+1]`      |
| BitRight  |   @    | bitwise left shift ($\frac{ceil}{2^n}$)                       |      `mem[ptr] >>= mem[ptr+1]`      |
| DivMode   |   %    | module from divide                                            |      `mem[ptr] %= mem[ptr+1]`       |
| RandByte  |   ~    | write into ceil random number                                 |     `mem[ptr] = random(0, 255)`     |
| WritePtr  |   ?    | Write in ceil her number                                      |          `mem[ptr] = ptr`           |
| WriteMax  |   _    | Write in ceil max value                                       |          `mem[ptr] = 255`           |
| GOTORight |   \`   | move ip (instruction pointer) on right                        |          `ip += mem[ptr]`           |
| GOTOLeft  |   '    | move ip (instruction pointer) on left                         |          `ip -= mem[ptr]`           |
| CopyData  |   ^    | Copy data in next ceil and move pointer                       |   `mem[ptr+1] = mem[ptr]; ptr++`    |
| DataRight |   {    | Copy data in next ceil and move pointer                       | `move(mem[ptr], mem[ptr+1]); ptr++` |
| DataLeft  |   }    | Copy data in prev ceil and move pointer                       | `move(mem[ptr], mem[ptr-1]); ptr--` |
| DataSwap  |   =    | Swap data between ceil and next ceil                          |    `swap(mem[ptr], mem[ptr+1])`     |
| CharCeil  |   .    | Print n symbol in ASCII table                                 |      `print(ascii(mem[ptr]))`       |
| NumCeil   |   :    | Print current ceil                                            |          `print(mem[ptr])`          |
| ReadChar  |   ,    | Accept input char and write in ceil                           |    `mem[ptr] = byte(inpChar())`     |
| ReadNum   |   ;    | Accept input number and write in ceil                         |     `mem[ptr] = int(inpStr())`      |
| DetStop   |   $    | Stop the program and print: ip, ptr, mem[ptr]                 |                 `-`                 |
| FuckStop  |   &    | Stop the program and pring: ip, all ceils                     |                 `-`                 |
| BoriStop  |   !    | Just stop the program                                         |                 `-`                 |
| TireStop  |   #    | Overwrites all cells with zeros                               |    `fill(0, mem.start, mem.end)`    |
| JmpRight  |   j    | Move pointer on the right on ceil value                       |          `ptr += mem[ptr]`          |
| JmpLeft   |   b    | Move pointer on the left on ceil value                        |          `ptr -= mem[ptr]`          |
| ResCar    |   r    | Reset pointer in the start                                    |              `ptr = 0`              |
| EndCar    |   e    | Move pointer in the end                                       |           `ptr = mem.len`           |


## Constructions
* ## Cycle - `[...]`
    Repeat code in braces while `mem[ptr]` not equals 0 (pointer can move)
    
    ### Example:
    ```
    [>.]
    ```
    ### Transcript:
    ```
    while (mem[ptr] != 0)
    {
        ptr++;
        print(ascii(mem[ptr])); 
    }
    ```
* ## Comment - `\...\`
    Code comments (text ignored by the compiler)

    ### Example:
    ```
    \Java is worst\
    ```
    ### Transcript:
    ```
    -
    ```
* ## Сondition - `(...)`
    Code into braces running only if `mem[ptr]` equals 0
    ### Example:
    ```
    (>+<-)
    ```
    ### Transcript:
    ```
    if (mem[ptr] == 0)
    {
        ptr++;
        mem[ptr]++;
        ptr--;
        mem[ptr]--;
    }
    ```
* ## Fast fill - `"..."`
    Converting text via ASCII and fill ceil starts with current ceil (pointer doesn`t move)
    ### Example:
    ```
    "Hello World"
    ```
    ### Transcript:
    ```
    string s = "Hello world";
    fill(s, mem[ptr], mem[ptr+s.len])
    ```