using PointsBet_Backend_Online_Code_Test;

string[] emptyArray = { };
Console.WriteLine("Empty Array");
Console.WriteLine(emptyArray.ToCommaSeparatedList("\""));

string[] nullArray = null;
Console.WriteLine("Null Array");
Console.WriteLine(nullArray.ToCommaSeparatedList("\""));

Console.WriteLine("Array with Null, Empty and Whitespace");
string[] testArrayWithNullEmptyAndWhitespace = { "red", null, "", " ", "tail" };
Console.WriteLine(testArrayWithNullEmptyAndWhitespace.ToCommaSeparatedList("\""));

Console.WriteLine("Ideal Array");
string[] testArray = { "red", "fox" };
Console.WriteLine(testArray.ToCommaSeparatedList("\""));
Console.ReadLine();
