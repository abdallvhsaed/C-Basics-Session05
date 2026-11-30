namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?
            //Book B1 = new Book();
            //Console.WriteLine(B1.password);
            //it's error because password field has protection level

            #endregion
            #region question 2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            //Why ?
            //Book B1 = new Book();
            //Console.WriteLine(B1.copiesInStock);
            //it will print 5 because the internal access modifire anyclass inside the project can use it


            #endregion
            #region question 3
            //Add a public string Title; field to Book. Set it and print it from Main.
            Book book = new Book();
            book.Title = "the way for success";
            Console.WriteLine(book.Title);
            #endregion
        }
    }
}
