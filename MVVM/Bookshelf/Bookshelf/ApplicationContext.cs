using System.Data.Entity;
using Bookshelf;

public class ApplicationContext : DbContext
{
    public ApplicationContext() : base("DefaultConnection") { }

    public DbSet<Book> Books { get; set; }
}
