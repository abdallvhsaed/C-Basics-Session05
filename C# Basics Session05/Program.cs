using Microsoft.VisualBasic;
using System.Drawing;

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
            //Book book = new Book();
            //book.Title = "the way for success";
            //Console.WriteLine(book.Title);
            #endregion
            #region question 4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it.
            //Book book = new Book
            //{
            //    Title = "A Brief History of Time",
            //    Genre = Genre.Science
            //};
            //Console.WriteLine(book.Genre);

            #endregion
            #region question 5
            //Using the Genre enum above, print the underlying int value of
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            //Console.WriteLine((int)Genre.Fiction);    
            //Console.WriteLine((int)Genre.NonFiction); 
            //Console.WriteLine((int)Genre.Science);
            #endregion
            #region question 6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);
            #endregion
            #region question 7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it
            //Genre genre = Genre.Fiction;
            //string genreName = genre.ToString();
            //Console.WriteLine(genreName); 
            #endregion
            #region question 8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //print the result.
            //string genreText = "Science";
            //Genre genre = Enum.Parse<Genre>(genreText);
            //Console.WriteLine(genre);
            #endregion
            #region question 9
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion.Print "Unknown genre" if it fails.
            string genreText = "Mystery";

            if (Enum.TryParse<Genre>(genreText, out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre"); 
            }
            #endregion
        }
    }
}
