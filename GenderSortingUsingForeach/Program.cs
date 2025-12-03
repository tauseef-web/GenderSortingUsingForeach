using System.Diagnostics.CodeAnalysis;

Char[] gender = { 'm', 'm', 'f', 'f', 'm', 'f', 'm', 'f' ,'f'};

int maleCount = 0, femaleCount = 0;

foreach (char c in gender)
{
    if (c == 'm')
    {
        maleCount++;
    }
    if (c == 'f')
    {
        femaleCount++;
    }
}
    Console.WriteLine($" Total male is {maleCount} and Total female is {femaleCount}");