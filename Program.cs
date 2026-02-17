Console.Write("Enter Number: ");
string firsNumber = Console.ReadLine()!;
int firstNumber = Convert.ToInt32(Console.ReadLine());
if (firstNumber % 2 == 1)
{
          Console.WriteLine("Number is an odd number");
}
else if(firstNumber % 2 == 0)
{
          Console.WriteLine("Number is an Even Number");
}

Console.Write("Enter Number: ");
int number = Convert.ToInt32(Console.ReadLine());

if (number % 5 == 0 && number % 7 == 0)
{
          Console.WriteLine(true);
}
else
{
          Console.WriteLine(false);
}

Console.Write("Enter a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter b: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter h: ");
double h = Convert.ToDouble(Console.ReadLine());
double ab = a + b;
double area = (ab / 2) * h;
Console.WriteLine(area);

ushort num1 =  52130;
sbyte num2 = -115;
int num3 = 4825932;
byte  num4 =  97;
short num5 = -10000;
ushort num6 = 20000;
byte num7 = 224;
int num8 = 970700000;
byte num9 = 112;
sbyte num10 = -44;
int num11 = -1000000;
int num12 = 1990;
long num13 = 123456789123456789;
float float1 = 5f;
decimal deci = -5.01m;
float decim = 34.567839023f;
double doublee = 12.345;
decimal decii = 8923.1234857m;
double doub = 3456.091124875956542151256683467;


double a = 0.1 + 0.2;
double b = 0.4;

double sub = a-b;
double comp = 0.000001;

if(sub <= comp)
{
   Console.WriteLine("A == B");
}
else if (sub > comp)
{
          Console.WriteLine("B is greater than A");
}
else
{
          Console.WriteLine("A is less than B");
}

bool isMale = true;

string hello = "Hello";
string world = " World";
string concat = hello + world;
Object var  = concat;
Console.WriteLine(var);

string hello = "Hello";
string world = " World";
string concat = hello + world;
Object var  = concat;
string thirdVar = (string)var;
Console.WriteLine(thirdVar);




