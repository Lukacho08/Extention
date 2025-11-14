
using Extention;
using Extention.Extentions;

Console.WriteLine("This is a test sentence.".WordCount());
Console.WriteLine("C# is awesome!".WordCount());

var items = new List<string> { "apple", null, "banana", null, "cherry" };
var filtered = items.WhereNotNull();
Console.WriteLine(string.Join(", ", filtered));

DateTime today = DateTime.Now;
Console.WriteLine(today.ToFriendlyDate());

int number = 10;
Console.WriteLine(number.IsInRange(5, 15));
Console.WriteLine(number.IsInRange(15, 20));

var numbers = new List<int> { 1, 2, 3, 4, 5 };
numbers.ReverseList();
Console.WriteLine(string.Join(", ", numbers));