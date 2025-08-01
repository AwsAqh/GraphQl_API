namespace GraphQl_app.DI;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using GraphQl_app.models;

public class AddDBContext: DbContext
{
    private readonly DbContext _dbContext;
    public AddDBContext(DbContextOptions<AddDBContext> options) : base(options) { }
    public DbSet<Author> Authors {get; set; }
    public DbSet<Book> Books{ get; set; }




}
