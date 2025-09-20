namespace LibraryLoanSystem.Models
{
  public class Book
  {
    public String Title { get; set; }
    public String Author { get; set; }
    public String ISBN { get; set; }
    
    public bool IsBorrowed { get; set; }
    public Book(String title, String author, String isbn){
      Title = title;
      Author = author;
      ISBN = isbn;
      IsBorrowed = false;
    }

    public override string ToString()
    {
      return $"{Title} by {Author} (ISBN: {ISBN}) - {(IsBorrowed ? "Borrowed" : "Avaialable")}";
    }
  }
}
