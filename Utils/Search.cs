using System.Collections.Generic;
using System.Linq;
using LibraryLoanSystem.Models;

namespace LibraryLoanSystem.Utils
{
  public static class Search
  {
    public static List<Book> SearchBooksByKeyword(List<Book> books, string keyword)
    {
      return books.Where(b => b.Title.ToLower().Contains(keyword.ToLower()) || b.Author.ToLower().Contains(keyword.ToLower())).ToList();
    }

    public static Customer GetCustomerById(List<Customer> customers, Guid customerId)
    {
      return customers.FirstOrDefault(c => c.CustomerId == customerId);
    }
  }
}
