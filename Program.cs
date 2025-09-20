using System;
using System.Collections.Generic;
using LibraryLoanSystem.Models;
using LibraryLoanSystem.Services;
using LibraryLoanSystem.Utils;

namespace LibraryLoanSystem
{
  class Program
  {
    static void Main(string[] args)
    {
      List<Book> books = new List<Book>() {
        new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"),
        new Book("To Kill a Mockingbird", "Harper Lee", "9780061120084"),
        new Book("1984", "George Orwell", "9780451524935"),
        new Book("Pride and Prejudice", "Jane Austen", "9781503290563"),
        new Book("The Catcher in the Rye", "J.D. Salinger", "9780316769488")
      };
      List<Customer> customers = new List<Customer>();
      ILoanService loanService = new LoanService();

      while(true)
      {
        Console.WriteLine("========================================");
        Console.WriteLine("Library Loan System");
        Console.WriteLine("1. New Customer");
        Console.WriteLine("2. Browse Books List");
        Console.WriteLine("3. Search Book");
        Console.WriteLine("4. Borrow Book");
        Console.WriteLine("5. Return Book");
        Console.WriteLine("q. Quit");

        string choice = Console.ReadLine();
        if (choice == "q") break;

        switch(Int32.Parse(choice))
        {
          case 1:
          {
            Console.Write("Enter customer name: ");
            string name = Console.ReadLine() ?? "";

            Customer newCustomer = new Customer(name);

            customers.Add(newCustomer);
            Console.WriteLine("New customer added. Your customer ID is " + newCustomer.CustomerId);
            break;
          }
          case 2:
          {
            Console.WriteLine("Books List:");
            foreach (var book in books)
            {
              Console.WriteLine(book);
            }
            break;
          }
          case 3:
          {
            List<Book> foundBooks = new List<Book>();
            Console.Write("Enter keyword to search (Title/Author): ");
            foundBooks = Search.SearchBooksByKeyword(books, Console.ReadLine() ?? "");
            if (foundBooks.Count == 0)
            {
              Console.WriteLine("No books found with that keyword.");
              break;
            }
            foreach (var book in foundBooks)
            {
              Console.WriteLine(book);
            }
            break;
          }
          case 4:
          {
            Console.Write("Enter customer ID: ");
            Guid borrowCustomerId = Guid.Parse(Console.ReadLine() ?? "");
            
            Customer borrowCustomer = Search.GetCustomerById(customers, borrowCustomerId);
            if (borrowCustomer == null)
            {
              Console.WriteLine("Customer not found. Please register first.");
              break;
            }

            Console.Write("Enter book title to borrow: ");
            string borrowTitle = Console.ReadLine() ?? "";
            var foundBooks = Search.SearchBooksByKeyword(books, borrowTitle);
            if (foundBooks.Count == 0)
            {
              Console.WriteLine("No books found with that title.");
              break;
            }

            loanService.BorrowBook(borrowCustomer, foundBooks[0]);
            break;
        }
          case 5:
            {
            Console.Write("Enter customer ID: ");
            Guid borrowCustomerId = Guid.Parse(Console.ReadLine() ?? "");
            
            Customer borrowCustomer = Search.GetCustomerById(customers, borrowCustomerId);
            if (borrowCustomer == null)
            {
              Console.WriteLine("Customer not found. Please register first.");
              break;
            }

            Console.WriteLine("Currently borrowed books: ");
            foreach(var book in borrowCustomer.BorrowedBooks)
            {
              Console.WriteLine(book);
            }
            Console.Write("Enter book title to return: ");
            string returnTitle = Console.ReadLine() ?? "";
            var returnBooks = Search.SearchBooksByKeyword(borrowCustomer.BorrowedBooks, returnTitle);
            if (returnBooks.Count == 0)
            {
              Console.WriteLine("No books found with that title. Please make sure you typed correctly.");
              break;
            }
            loanService.ReturnBook(borrowCustomer, returnBooks[0]);
            break;
            }
        }
      }
    }
  }
}
