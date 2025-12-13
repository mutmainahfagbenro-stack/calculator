Console.WriteLine("Simple calculator");
Console.WriteLine("input your number");
int num1 =int.Parse(Console.ReadLine()!);

Console.WriteLine("choose your Operator(+,-,*,/,%)");
string Operator = Console.ReadLine()!;

Console.WriteLine("input your number");
int num2 = int.Parse(Console.ReadLine()!);

string result ="";

switch (Operator)
{
    case "+'":
        Console.WriteLine($"{num1} +{num2} is {num1+num2}");
        break;
    case "-":
        Console.WriteLine($"{num1} - {num2} is {num1-num2}");
        break;
    case "*":
        Console.WriteLine($"{num1} * {num2} is {num1*num2}");
        break;
    case "/":
        Console.WriteLine($"{num1} / {num2} is {num1/num2}");
        break;
    case "%":
        Console.WriteLine($"{num1} % {num2} is {num1%num2}");
        break;
        

}    
Console.WriteLine("Do you want to continue ? (yes/no):");
 string input = Console.ReadLine()!;

if(input == "no")
{
    Console.WriteLine("Bye! Thank you for using the calculator");
}
else 
Console.WriteLine("You can continue");

do
{

Console.WriteLine("Simple calculator");
Console.WriteLine("input your number");
int f1= int.Parse(Console.ReadLine()!);

Console.WriteLine("choose your Operator(+,-,*,/,%)");
string Operation = Console.ReadLine()!;

Console.WriteLine("input your number");
int f2 = int.Parse(Console.ReadLine()!);

string answer ="";

switch (Operator)
    {
    case "+":
        Console.WriteLine($"{f1}+{f2} is{f1+f2}");
        break;
    case "-":
        Console.WriteLine($"{f1}-{f2}is{f1-f2}");
        break;
    case "*":
        Console.WriteLine($"{f1}*{f2}is{f1*f2}");
        break;
    case "/":
        Console.WriteLine($"{f1}/{f2}is{f1/f2}");
        break;
    case "%":
        Console.WriteLine($"{f1}%{f2}is{f1%f2}");
        break;

        Console.WriteLine("Do you want to continue ? (yes/no):");
        string option = Console.ReadLine()!;
        }    }

  while (input == "no");
{
    Console.WriteLine("Bye!Thank you for using the calculator");
}
 

    

















     