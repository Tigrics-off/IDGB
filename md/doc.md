# IDGB Documentation
### [<- back](../readme.md)
## What’s the point?
A number of memory cells are created (256 by default), along with a pointer to one of them (starting at zero). The pointer can be moved left or right, and the cell it points to can be manipulated. This is done using single-character commands as well as two-character constructs (consisting of an opening and a closing character).
## Command
|Name     |Symbol |Description                       |Pseudocode                     |
|---------|:-----:|----------------------------------|:-----------------------------:|
|RightPtr |   >   |Move pointer to the right         |`ptr++`                        |
|LeftPtr  |   <   |Move pointer to the left          |`ptr--`                        |
|IncCell  |   +   |Increment the current cell        |`mem[ptr]++`                   |
|DecCell  |   -   |Decrement the current cell        |`mem[ptr]--`                   |
|MlpCell  |   *   |Multiplies                        |`mem[ptr] *= mem[ptr+1]`       |
|DivCell  |   /   |Divides (zero protection)         |`mem[ptr] /= mem[ptr+1]`       |
|BitLeft  |  \|   |Bitwise left shift                |`mem[ptr] <<= mem[ptr+1]`      |
|BitRight |   @   |Bitwise right shift               |`mem[ptr] >>= mem[ptr+1]`      |
|DivMode  |   %   |Modulo                            |`mem[ptr] %= mem[ptr+1]`       |
|RandByte |   ~   |Write into cell random number     |`mem[ptr] = random(0, 255)`    |
|WritePtr |   ?   |Write in cell her number          |`mem[ptr] = ptr`               |
|WriteMax |   _   |Write in cell max value           |`mem[ptr] = 255`               |
|GOTOLef  |   q   |Move instruction pointer on left  |`ip -= mem[ptr]`               |
|GOTORig  |   w   |Move instruction pointer on right |`ip += mem[ptr]`               |
|CopyData |   ^   |Copy cell in next and move pointer|`mem[ptr+1] = mem[ptr];ptr+`   |
|DataRight|   }   |Move cell in next and move pointer|`mv(mem[ptr], mem[ptr+1]);ptr+`|
|DataLeft |   {   |Move cell in prev and move pointer|`mv(mem[ptr], mem[ptr-1]);ptr-`|
|DataSwap |   =   |Swap data in cell and next cell   |`swap(mem[ptr], mem[ptr+1])`   |
|CharCell |   .   |Print n symbol in ASCII table     |`print(ascii(mem[ptr]))`       |
|NumCell  |   :   |Print current cell                |`print(mem[ptr])`              |
|ReadChar |   ,   |Write input char in cell          |`mem[ptr] = byte(inpChar())`   |
|ReadNum  |   ;   |Write input number in cell        |`mem[ptr] = int(inpStr())`     |
|DetStop  |   $   |Stop and print: ip, ptr, mem[ptr] |`-`                            |
|FuckStop |   &   |Stop and print: ip, all cells     |`-`                            |
|BoriStop |   !   |Just stop                         |`-`                            |
|TireStop |   #   |Overwrites all cells with zeros   |`fill(0, mem)`                 |
|XorCell  |   x   |XOR-ing cells                     |`mem[ptr] ^= mem[ptr+1]`       |
|KeyInter |   k   |Stop program until press any key  |`inpChar()`                    |
|JmpRight |   j   |Move pointer on the right on cell |`ptr += mem[ptr]`              |
|JmpLeft  |   b   |Move pointer on the left on cell  |`ptr -= mem[ptr]`              |
|ResCar   |   r   |Reset pointer in the start        |`ptr = 0`                      |
|EndCar   |   e   |Move pointer in the end           |`ptr = mem.end`                |
|ClrTer   |   c   |Clear terminal                    |`-`                            |
|DrawMem  |   d   |Print all cell start-current ASCII|`print(ascii(mem[0..ptr]))`    |
|PlsCell  |   P   |Addition                          |`mem[ptr] += mem[ptr+1]`       |
|MinCell  |   M   |Subtraction                       |`mem[ptr] -= mem[ptr+1]`       |
|SavSlot  |   s   |Save position in first empty slot |`slots[first] = ptr`           |
|JmpSlot  |  1-9  |Jump pointer in current slot value|`ptr = slots[n]`               |
|ResSlot  |   0   |Erase all slots data              |`fill(-1, slots)`              |
## Constructions
* ### Cycle - `[...]`
    Repeat code in braces while `mem[ptr]` not equals 0 (pointer can move)
    
    #### Example:
    ```cs
    [>.]
    ```
    #### Transcript:
    ```cs
    while (mem[ptr] != 0)
    {
        ptr++;
        print(ascii(mem[ptr])); 
    }
    ```
* ### Comment - `\...\`
    Code comments (text ignored by the compiler)

    #### Example:
    ```cs
    \Java is worst\
    ```
    #### Transcript:
    ```
    -
    ```
* ### Condition - `(...)`
    Code into braces running only if `mem[ptr]` equals 0
    #### Example:
    ```cs
    (>+<-)
    ```
    #### Transcript:
    ```cs
    if (mem[ptr] == 0)
    {
        ptr++;
        mem[ptr]++;
        ptr--;
        mem[ptr]--;
    }
    ```
* ### Fast fill - `"..."`
    Converting text via ASCII and fill cell starts with current cell (pointer doesn`t move)
    #### Example:
    ```cs
    "Hello World"
    ```
    #### Transcript:
    ```cs
    string s = "Hello world";
    fill_ascii(s, mem[ptr], mem[ptr+s.len])
    ```
* ### Fast num - `'...'`
    Fills the cells with values from within itself
    #### Example:
    ```cs
    '104 42 33 15'
    ```
    #### Transcript:
    ```cs
    num[] s = [104, 42, 33, 15]
    fill_num(s, mem[ptr], mem[ptr+s.len])
    ```
## Error Codes
* `0264` - Divide by zero (ZeroDiv)
* `0313` - Didn`t closed comment (Comment)
* `1562` - Out of memory bounds (OutOfBnd)
* `6202` - Attempt to write an excessive amount of data to memory using FastFill or FastNum (FastTooBig)
* `6146` - File not found or not said (FileNotFound)