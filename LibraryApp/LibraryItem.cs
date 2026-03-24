namespace LibraryApp;

public class LibraryItem
{
    private string title;
    private string author;
    
    public LibraryItem(string title, string author)
    {
        this.title = title;
        this.author = author;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Title: {title}, Author: {author}");
    }
}

 class Book : LibraryItem
{
    private int PageCount;

    public Book(string title, string author, int pageCount)
        : base(title, author)
    {
        this.PageCount = pageCount;
    }

    public void DisplayBookInfo()
    {
        DisplayInfo();
        Console.WriteLine($"Page count: {PageCount}");
    }
}

 class DVD : LibraryItem
 {
     private int Duration;

     public DVD(string title, string author, int duration)
         : base(title, author)
     {
         this.Duration = duration;
     }

     public void DisplayDVDInfo()
     {
         DisplayInfo();
         Console.WriteLine($"Duration: {Duration}");
     }
 }

 class Magazine : LibraryItem
 {
     private int IssueNumber;

     public Magazine(string title, string author, int issueNumber)
         : base(title, author)
     {
         this.IssueNumber = issueNumber;
     }

     public void DisplayMagazineInfo()
     {
         DisplayInfo();
         Console.WriteLine($"Issue number: {IssueNumber}");
     }
 }
 