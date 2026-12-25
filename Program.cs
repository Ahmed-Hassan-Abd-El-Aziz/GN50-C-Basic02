namespace GN50_C_Basic02_C_Basic02;

// Shape required by the instructor's recording: one repository per assignment, each answer
// inside a #region Question N block with the question text from the sheet above it.
internal class Program
{
    static void Main(string[] args)
    {
        #region Question 1
        // All questions use the same theme: a Book with a Title and Pages. Try each one yourself
        // before checking the answer.
        {
            object boxed = new Book("Clean Code", 464);
            Console.WriteLine(boxed);            // ToString() is called through the override
            Console.WriteLine($"Runtime type: {boxed.GetType().Name}");
        }
        #endregion

        #region Question 2
        // Create a Book class with a Title (string) and Pages (int). Create a Book object and store
        // it in a variable of type object. Print it.
        {
            var book = new Book("Clean Code", 464);
            Console.WriteLine($"ToString()   : {book}");
            Console.WriteLine($"Equals(self) : {book.Equals(book)}");
            Console.WriteLine($"GetHashCode(): {book.GetHashCode()}");
            Console.WriteLine($"GetType()    : {book.GetType()}");
        }
        #endregion

        #region Question 3
        // Using the Book class above, print the result of calling ToString(), Equals() (compare
        // book with itself), GetHashCode(), and GetType() on book.
        {
            Console.WriteLine("int pages = \"464\";  -> compile-time error (string is not an int).");
            // Console.WriteLine(int pages = "464"); // does not compile, that is the point
            int pages = 464;                     // fix: use a real integer literal
            Console.WriteLine($"Fixed: int pages = {pages};");
        }
        #endregion

        #region Question 4
        // Look at the line below. Is it a compile-time error, a runtime error, or a logical error?
        // Fix it. int pages = "464";
        {
            try
            {
                int zero = 0;
                int result = 10 / zero;          // DivideByZeroException
                Console.WriteLine(result);       // never reached
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Done");
            }
        }
        #endregion

        #region Question 5
        // Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot
        // divide by zero", and then prints "Done" in a finally block.
        {
            int pages = 300;
            double asDouble = pages;             // implicit, widening conversion
            Console.WriteLine($"int {pages} -> double {asDouble}");
        }
        #endregion

        #region Question 6
        // Declare an int pages = 300; then store it in a double variable without using a cast.
        {
            double price = 49.99;
            int whole = (int)price;              // truncates, does not round
            Console.WriteLine($"double {price} -> int {whole}");
        }
        #endregion

        #region Question 7
        // Declare a double price = 49.99; then convert it into an int using a cast.
        {
            string pagesText = "464";
            int pages = Convert.ToInt32(pagesText);
            Console.WriteLine($"\"{pagesText}\" -> {pages} ({pages.GetType().Name})");
        }
        #endregion

        #region Question 8
        // Given string pagesText = "464";, convert it into an int using the Convert class.
        {
            string yearText = "2023";
            int year = int.Parse(yearText);
            Console.WriteLine($"int.Parse(\"{yearText}\") -> {year}");

            string badText = "abc";
            if (int.TryParse(badText, out int badValue))
                Console.WriteLine($"Parsed {badValue}");
            else
                Console.WriteLine($"Invalid number (TryParse returned false for \"{badText}\")");
        }
        #endregion

        #region Question 9
        // Given string yearText = "2023";, convert it using int.Parse(). Then given string badText
        // = "abc";, use int.TryParse() to safely try converting it, and print "Invalid number" if
        // it fails.
        {
            int pages = 464;
            string text = pages.ToString();
            Console.WriteLine($"value: {text}, type: {text.GetType()}");
        }
        #endregion

        #region Question 10
        // Given int pages = 464;, convert it into a string using ToString() and print its type
        // using GetType() to prove it's now a string. 1 Declare int copies = 100;. Box it into an
        // object variable, then unbox it back into a new int variable, and print both.
        {
            int copies = 100;
            object boxed = copies;               // boxing: value copied to the heap
            int unboxed = (int)boxed;            // unboxing: value copied back
            Console.WriteLine($"original {copies}, boxed {boxed}, unboxed {unboxed}");
        }
        #endregion

        #region Question 11
        // Declare an int? year = null;. Print whether it has a value, then assign it 2023 and print
        // its value.
        {
            int? year = null;
            Console.WriteLine($"HasValue: {year.HasValue}");
            year = 2023;
            Console.WriteLine($"HasValue: {year.HasValue}, Value: {year.Value}");
        }
        #endregion

        #region Question 12
        // Declare a string? reviewer = null;. Print whether it is null.
        {
            string? reviewer = null;
            Console.WriteLine($"reviewer is null: {reviewer is null}");
        }
        #endregion

        #region Question 13
        // Declare a Book? book = null;. Use ?. to safely read book.Title without crashing the
        // program, and print the result.
        {
            Book? book = null;
            Console.WriteLine($"book?.Title -> {book?.Title ?? "(null, no crash)"}");
        }
        #endregion

        #region Question 14
        // Using title from the previous question, use ?? to print "Untitled" if title is null. Then
        // use ??= to assign title the value "Untitled" only if it's still null.
        {
            string? title = null;
            Console.WriteLine($"title ?? \"Untitled\" -> {title ?? "Untitled"}");
            title ??= "Untitled";                // assigns only because it is still null
            Console.WriteLine($"after ??= -> {title}");
            title ??= "Never used";              // already has a value, so nothing changes
            Console.WriteLine($"after second ??= -> {title}");
        }
        #endregion

        #region Question 15
        // Given string? name = "Ahmed"; (you are sure it's not null here), assign it to a
        // non-nullable string confirmedName using the ! operator.
        {
            string? name = "Ahmed";
            string confirmedName = name!;        // we are sure it is not null here
            Console.WriteLine($"confirmedName length: {confirmedName.Length}");
        }
        #endregion



    }
}
