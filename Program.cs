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

    }
}
