using GraphQl_app.DI;
using GraphQl_app.models;
using Microsoft.EntityFrameworkCore;
namespace GraphQl_app.GraphQl
{
    public class Query
    {

        private readonly AddDBContext _dbContext;

        public Query(AddDBContext dbContext) { _dbContext = dbContext; }
        public IQueryable<Author> GetAuthor(AddDBContext _dbContext) => _dbContext.Authors;

        public IQueryable<Author> GetAuthorByName(AddDBContext _dbContext, string name) => _dbContext.Authors.Where(a => a.Name.Contains(name));

        public Task<Book> GetBookById(AddDBContext _dbContext, int id) => _dbContext.Books.FindAsync(id).AsTask();

        public IQueryable<Book> GetBooks(AddDBContext dbContext) => dbContext.Books.Include(b => b.Author);
    }

    public class Mutation
    {
        private readonly AddDBContext _dbContext;
        public Mutation(AddDBContext dbContext) { _dbContext = dbContext; }

        public async Task<Author> AddAuthor(AddDBContext dBContext, string name, List<int>? bookIds)
        {
            Author newAuthor=new Author();
            newAuthor.Name=name;
         
            await dBContext.Authors.AddAsync(newAuthor);
            dBContext.SaveChanges();
            return newAuthor;

        }

        public async Task<Book> AddBook(AddDBContext dBContext, string title,int authorId)
        {
            Book newBook = new Book();
            newBook.Title = title;
            newBook.AuthorId = authorId;
            await dBContext.Books.AddAsync(newBook);
            dBContext.SaveChanges();
            return newBook;

        }


    }
}
