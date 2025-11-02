

/*///////////////////////////////////////////////////////////////////////////////////////////Task 1  //
using System.Transactions;

int count = 0;
int total = 0;
int avg = 0;
int[] array = { 1, 2, 3, 4, 5,9 };
for (int i = 0; i < array.Length; i++)

{
    total = total + array[i];
    count++;
    avg = total / count;
  
}
Console.WriteLine($" the average is {avg}");
for (int i = 0; i < array.Length; i++)
{ 
if (array[i] > avg) 

{ Console.WriteLine($"{array[i]} is above the average");}}*/
//...................................................//
////////////////////////////////////////////////////////////////////////////////Task  2//.......................................................................////////////////////////////////////////////////////////////////////////////////

/*for (int i = 1;i<6 ;i++)
{ Console.WriteLine($"enter the number {i}");
    Console.ReadLine();
}*/
/*Console.WriteLine("enter your first number");
int input_1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("enter your second number");
int input_2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter your third number");
int input_3 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter your fourth number");
int input_4 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter your fifth number");
int input_5 = Convert.ToInt32(Console.ReadLine());
List<int> list = new List<int>();
list.Add(input_1);
list.Add(input_2);
list.Add(input_3);
list.Add(input_4);
list.Add(input_5);
for (int i = 4; i>=0 ; i--)
{ Console.Write(list[i]); }

//////////////////////////////////////////////////////////////////////////////////////////////////////////..............OR/////////////////////////////////
Console.WriteLine("write an array of numbers");
string inputs = Console.ReadLine();
for (int i = inputs.Length - 1; i >= 0; i--) 
Console.Write(inputs[i]);*/

/////////////////////////////////////////////////////////////////////////////////////////////////////////////Task 3...........................////////////////////////////////////////////////////////////////////////////////
Console.WriteLine("enter your string");
string input = Console.ReadLine();





Dictionary<char,int> freq = new Dictionary<char,int>();

foreach (var item in input)


    if (freq.ContainsKey(item))
    {
        freq[item]++;
             }

    else 
    { freq[item] = 1; }
foreach (var item in freq)
    if (item.Value == 1)
    {
       
        Console.WriteLine(item.Key);
        break;
    }
            







