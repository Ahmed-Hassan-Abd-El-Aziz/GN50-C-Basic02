namespace GNXX_C_Basic02;

// Shape required by the instructor's recording: one repository per assignment, each answer
// inside a #region Question N block with the question text from the sheet above it.
internal class Program
{
    static void Main(string[] args)
    {
        #region Question 1
        // Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in
        // a variable of type object. Print it.
        {
            object boxed = new Book("Clean Code", 464);
            Console.WriteLine(boxed);            // ToString() is called through the override
            Console.WriteLine($"Runtime type: {boxed.GetType().Name}");
        }
        #endregion
        #region Question 2
        // Using the Book class above, print the result of calling ToString(), Equals() (compare book with
        // itself), GetHashCode(), and GetType() on book.
        {
            var book = new Book("Clean Code", 464);
            Console.WriteLine($"ToString()   : {book}");
            Console.WriteLine($"Equals(self) : {book.Equals(book)}");
            Console.WriteLine($"GetHashCode(): {book.GetHashCode()}");
            Console.WriteLine($"GetType()    : {book.GetType()}");
        }
        #endregion

    }
}
