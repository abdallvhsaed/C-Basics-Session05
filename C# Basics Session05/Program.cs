namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?
            Book B1 = new Book();
            Console.WriteLine(B1.password);
            //it's error because password field has protection level

            #endregion

    }
    }
}
