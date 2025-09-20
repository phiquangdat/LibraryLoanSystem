using System.Collections.Generic;
using System.IO;
using LibraryLoanSystem.Models;

namespace LibraryLoanSystem.Utils
{
  public static class FileSaver
  {
    public static void SaveLoans(List<Customer> customers, string filePath = "loans.txt")
    {
      using StreamWriter writer = new StreamWriter(filePath);
      foreach (var customer in customers)
      {
        foreach (var book in customer.BorrowedBooks)
        {
          writer.WriteLine($"{book} is borrowed by {customer.Name}");
        }
      }
    }
  }
}
