using System;
using System.Collections.Generic;

namespace Library_Management_System
{
    class Program
    {
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string ISBN { get; set; }
            public bool IsAvailable { get; set; }

            public Book(string title, string author, string isbn, bool isAvailable = true)
            {
                this.Title = title;
                this.Author = author;
                this.ISBN = isbn;
                this.IsAvailable = isAvailable;
            }

            public void DisplayInfo()
            {
                Console.WriteLine($"{Title} by {Author} (ISBN: {ISBN}) - " +
                                  (IsAvailable ? "Available" : "Not Available"));
            }
        }

        public class Library
        {
            private List<Book> books = new List<Book>();
            public List<Book> Books => books; 

            public void AddBook(Book book)
            {
                books.Add(book);
            }

            public void RemoveBook(string isbn)
            {
                Book bookToRemove = null;
                foreach (var book in books)
                {
                    if (book.ISBN == isbn)
                    {
                        bookToRemove = book;
                        break;
                    }
                }

                if (bookToRemove != null)
                {
                    books.Remove(bookToRemove);
                    Console.WriteLine($"Book '{bookToRemove.Title}' removed.");
                }
                else
                {
                    Console.WriteLine("Book not found");
                }
            }

            public void DisplayBooks()
            {
                Console.WriteLine("\nAll books:");
                foreach (var book in books)
                {
                    book.DisplayInfo();
                }
            }
        }

        public class LibraryCard
        {
            public int CardNumber { get; set; }
            private List<Book> borrowedBooks = new List<Book>();

            public LibraryCard(int cardnumber)
            {
                this.CardNumber = cardnumber;
            }

            public void BorrowBook(Book book)
            {
                if (book.IsAvailable)
                {
                    borrowedBooks.Add(book);
                    book.IsAvailable = false;
                    Console.WriteLine($"Book '{book.Title}' borrowed.");
                }
                else
                {
                    Console.WriteLine($"Book '{book.Title}' not available.");
                }
            }

            public void ReturnBook(Book book)
            {
                if (borrowedBooks.Contains(book))
                {
                    borrowedBooks.Remove(book);
                    book.IsAvailable = true;
                    Console.WriteLine($"Book '{book.Title}' returned.");
                }
            }
        }

        public class User
        {
            public string Name { get; set; }
            public LibraryCard Card { get; set; }

            public User(string name, LibraryCard card)
            {
                this.Name = name;
                this.Card = card;
            }

            public void BorrowBook(Book book)
            {
                Card.BorrowBook(book);
            }

            public void ReturnBook(Book book)
            {
                Card.ReturnBook(book);
            }
        }

        public class Librarian : User
        {
            public Librarian(string name, LibraryCard card) : base(name, card) { }

            public void AddBook(Library library, Book book)
            {
                library.AddBook(book);
            }

            public void RemoveBook(Library library, string isbn)
            {
                library.RemoveBook(isbn);
            }

            public void DisplayBooks(Library library)
            {
                library.DisplayBooks();
            }
        }

        static void Main(string[] args)
        {
            Library library = new Library();

            Librarian librarian = new Librarian("Ali", new LibraryCard(220));

           
            librarian.AddBook(library, new Book("Clean Code", "Robert C. Martin", "111"));
            librarian.AddBook(library, new Book("C# in Depth", "Jon Skeet", "222"));

           
            librarian.DisplayBooks(library);

            
            User user = new User("Hatem", new LibraryCard(225));

            
            Book bookToBorrow = library.Books[0];
            user.BorrowBook(bookToBorrow);

           
            user.BorrowBook(bookToBorrow);

            
            user.ReturnBook(bookToBorrow);

          
            librarian.DisplayBooks(library);



            librarian.RemoveBook(library, "222");

           
            librarian.DisplayBooks(library);
        }
    }
}
