using LibraryLoanSystem.Models;
using System;

namespace LibraryLoanSystem.Services
{
  public class LoanService: ILoanService
  {
    public bool BorrowBook(Customer customer, Book book)
    {
      if (book.IsBorrowed) {
        Console.WriteLine("Book is already borrowed.");
        return false;
      }

      book.IsBorrowed = true;
      customer.BorrowedBooks.Add(book);
      Console.WriteLine($"{customer.Name} borrowed {book.Title}");
      return true;
    }
    public bool ReturnBook(Customer customer, Book book)
    {
      if (!book.IsBorrowed) {
        Console.WriteLine("Book was not borrowed.");
        return false;
      }

      book.IsBorrowed = false;
      customer.BorrowedBooks.Remove(book);
      Console.WriteLine($"{customer.Name} returned {book.Title}");
      return true;
    }
  }
}
