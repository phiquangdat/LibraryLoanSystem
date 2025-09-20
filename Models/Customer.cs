using System.Collections.Generic;

namespace LibraryLoanSystem.Models
{
  public class Customer
  {
   public String Name { get; set; } 
   public Guid CustomerId { get; set; }
   public List<Book> BorrowedBooks { get; set; }

   public Customer(String name){
    Name = name;
    CustomerId = Guid.NewGuid();
    BorrowedBooks = new List<Book>();
   }
  }
}
