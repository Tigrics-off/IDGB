# IDGB - I Dont Give a Brainfuck
![sheep](img/sheep.jpg)
## What is this?
I Dont Give a Brainfuck - An interpreted esoteric programming language 
designed to expand the capabilities of Brainfuck and evolve it into a full-fledged tool.
## How to use
1. Clone repository
    ```bash
    git clone --depth 1 https://github.com/Tigrics-off/IDGB.git
    cd IDGB
    ```
2. Create **.bf** file
3. Run the interpreter (.NET 10)
    ```bash
    dotnet run -- --file=<path_to_file>
    ```
4. You can specify the number of memory cells.
    ```bash
    dotnet run -- --file=<path_to_file> --mem=<count>
    ```
5. Enjoy

# IMPORTANT INFO
* [Original Braifuck Wikipedia](https://ru.wikipedia.org/wiki/Brainfuck)
* [Documentation](md/doc.md)
* ["Fuck you" into 130 languages](md/fuck.md)