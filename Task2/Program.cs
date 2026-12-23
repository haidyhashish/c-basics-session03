
using System;
using System.Text;

// Q01: String Immutability
string title = "clean code";

string upperTitle = title.ToUpper();

Console.WriteLine("Q01:");
Console.WriteLine(title);
Console.WriteLine(upperTitle);


// Q02: ReferenceEquals
string firstTitle = "Clean Code";
string secondTitle = "Clean Code";

Console.WriteLine("\nQ02:");
Console.WriteLine(object.ReferenceEquals(firstTitle, secondTitle));


// Q03: StringBuilder Append
StringBuilder bookBuilder = new StringBuilder();

bookBuilder.Append("Book List");
bookBuilder.Append(" - Updated");

Console.WriteLine("\nQ03:");
Console.WriteLine(bookBuilder);


// Q04: StringBuilder Replace
bookBuilder.Replace("Book List", "Library");

Console.WriteLine("\nQ04:");
Console.WriteLine(bookBuilder);


// Q05: String Concatenation (+)
string bookTitle = "Clean Code";
int pages = 464;

string sentence = "Book: " + bookTitle + ", Pages: " + pages;

Console.WriteLine("\nQ05:");
Console.WriteLine(sentence);


// Q06: String Interpolation
string sentence2 = $"Book: {bookTitle}, Pages: {pages}";

Console.WriteLine("\nQ06:");
Console.WriteLine(sentence2);


// Q07: String.Format
string sentence3 = string.Format("Book: {0}, Pages: {1}", bookTitle, pages);

Console.WriteLine("\nQ07:");
Console.WriteLine(sentence3);


// Q08: If / Else
Console.WriteLine("\nQ08:");

if (pages > 300)
{
    Console.WriteLine("Long Book");
}
else
{
    Console.WriteLine("Short Book");
}


// Q09: Logical AND (&&)
bool isAvailable = true;

Console.WriteLine("\nQ09:");

if (pages > 300 && isAvailable == true)
{
    Console.WriteLine("You can borrow this book");
}


// Q10: Switch Statement
string switchTitle = "Refactoring";

Console.WriteLine("\nQ10:");

switch (switchTitle)
{
    case "Clean Code":
        Console.WriteLine("Great choice!");
        break;

    case "Refactoring":
        Console.WriteLine("Nice pick!");
        break;

    default:
        Console.WriteLine("Never heard of it");
        break;
}


// Q11: Ternary Operator
string sizeLabel = pages > 300 ? "Long Book" : "Short Book";

Console.WriteLine("\nQ11:");
Console.WriteLine(sizeLabel);


// Books Array
string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };


// Q12: For Loop
Console.WriteLine("\nQ12:");

for (int i = 0; i < books.Length; i++)
{
    Console.WriteLine((i + 1) + ". " + books[i]);
}


// Q13: While Loop
Console.WriteLine("\nQ13:");

int index = 0;

while (index < books.Length)
{
    Console.WriteLine(books[index]);
    index++;
}


// Q14: Do-While Loop
Console.WriteLine("\nQ14:");

int count = 0;

do
{
    Console.WriteLine("Checking book...");
    count++;
}
while (count < 3);


// Q15: Foreach Loop
Console.WriteLine("\nQ15:");

foreach (string book in books)
{
    Console.WriteLine(book);
}


// Q16: Break
Console.WriteLine("\nQ16:");

foreach (string book in books)
{
    if (book == "Refactoring")
    {
        break;
    }

    Console.WriteLine(book);
}


// Q17: Continue
Console.WriteLine("\nQ17:");

foreach (string book in books)
{
    if (book == "The Pragmatic Programmer")
    {
        continue;
    }

    Console.WriteLine(book);
}


// Q18: Method with Return
Console.WriteLine("\nQ18:");

PrintFirstBook(books);


// Method Definition
void PrintFirstBook(string[] bookList)
{
    if (bookList.Length == 0)
    {
        return;
    }

    Console.WriteLine(bookList[0]);
}
