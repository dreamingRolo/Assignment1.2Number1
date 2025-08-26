/* Write a C# program to accept two integers and check whether they are 
equal or not. */
 

Console.WriteLine("Please enter an integer:");
int input1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Please enter another integer:");
int input2 = Convert.ToInt32(Console.ReadLine());

if (input1 == input2)
{
    Console.WriteLine($"{input1} and {input2} are equal");
}
else
{
    Console.WriteLine($"{input1} and {input2} are not equal");
}
