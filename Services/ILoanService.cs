using LibraryLoanSystem.Models;

namespace LibraryLoanSystem.Services
{
  public interface ILoanService
  {
    bool BorrowBook(Customer customer, Book book);
    bool ReturnBook(Customer customer, Book book);
  }
}
