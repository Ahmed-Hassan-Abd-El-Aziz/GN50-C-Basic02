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


    }
}
