using GraphQl_app.DI;
using GraphQl_app.models;

namespace GraphQl_app.GraphQl
{
    public class Mutation
    {
        private readonly AddDBContext _dbContext;
        public Mutation(AddDBContext dbContext) { _dbContext = dbContext; }

        public async Task<Author> AddAuthor(AddDBContext dBContext, string name, List<int>? bookIds)
        {
            Author newAuthor = new Author();
            newAuthor.Name = name;

            await dBContext.Authors.AddAsync(newAuthor);
            dBContext.SaveChanges();
            return newAuthor;

        }

        public async Task<Book> AddBook(AddDBContext dBContext, string title, int authorId)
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
