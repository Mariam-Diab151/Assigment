
// 1. جملة الشرط if / else
// ==========================================
int pages = 464;
if (pages > 300)
{
    Console.WriteLine("Long Book");
}
else
{
    Console.WriteLine("Short Book");
}

Console.WriteLine("----------------------------------");

// 2. الشرط المركب باستخدام &&
// ==========================================
bool isAvailable = true;
if (pages > 300 && isAvailable)
{
    Console.WriteLine("You can borrow this book");
}

Console.WriteLine("----------------------------------");


// 3. جملة الاختيار المتعدد switch
// ==========================================
string title = "Refactoring";
switch (title)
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

Console.WriteLine("----------------------------------");

// 4. المعامل الثلاثي (Ternary Operator)
// ==========================================
string sizeLabel = (pages > 300) ? "Long Book" : "Short Book";
Console.WriteLine(sizeLabel);

Console.WriteLine("----------------------------------");

// المصفوفة الأساسية المستخدمة في الأسئلة التالية
string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

// 5. حلقة for مع ترقيم العناصر
// ==========================================
for (int i = 0; i < books.Length; i++)
{
    Console.WriteLine($"{i + 1}. {books[i]}");
}

Console.WriteLine("----------------------------------");

// 6. حلقة while
// ==========================================
int whileIndex = 0;
while (whileIndex < books.Length)
{
    Console.WriteLine(books[whileIndex]);
    whileIndex++;
}

Console.WriteLine("----------------------------------");

// 7. حلقة do-while
// ==========================================
int count = 0;
do
{
    Console.WriteLine("Checking book...");
    count++;
} while (count < 3);

Console.WriteLine("----------------------------------");


// 8. حلقة foreach
// ==========================================
foreach (string book in books)
{
    Console.WriteLine(book);
}

Console.WriteLine("----------------------------------");


// 9. إيقاف الحلقة تماماً باستخدام break
// ==========================================
foreach (string currentBook in books)
{
    Console.WriteLine(currentBook);
    if (currentBook == "Refactoring")
    {
        break;
    }
}

Console.WriteLine("----------------------------------");

// 10. تخطي عنصر معين باستخدام continue
// ==========================================
foreach (string itemBook in books)
{
    if (itemBook == "The Pragmatic Programmer")
    {
        continue;
    }
    Console.WriteLine(itemBook);
}

Console.WriteLine("----------------------------------");

// 11. الخروج المبكر من الدالة باستخدام return
// ==========================================
void PrintFirstBook(string[] targetBooks)
{
    if (targetBooks == null || targetBooks.Length == 0)
    {
        return; // خروج مبكر من الدالة
    }

    Console.WriteLine(targetBooks[0]);
}

// استدعاء الدالة للتجربة
PrintFirstBook(books);