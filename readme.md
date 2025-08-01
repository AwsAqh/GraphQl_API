# GraphQL Books & Authors API

A modern GraphQL API built with ASP.NET Core, Entity Framework Core, and HotChocolate for managing books and authors with a MySQL database.

GraphQL is a great option for retrieving data in the way we want. We can explicitly ask for specific fields, not the whole data. This is especially useful for e-commerce applications where you might need different data for different pages.

**Example**: Instead of fetching all book details when you only need titles for a list view, GraphQL allows you to request only what you need:

```graphql
# Traditional REST might return all book data
# GraphQL allows you to request only specific fields
query {
  getBooks {
    title  # Only get titles, not author info, description, etc.
  }
}

# Or get books with minimal author info
query {
  getBooks {
    title
    author {
      name  # Only author name, not full author details
    }
  }
}
```

## 🚀 Features

- **GraphQL API** with HotChocolate framework
- **Entity Framework Core** for data access
- **MySQL Database** integration
- **Author Management** - Create and query authors
- **Book Management** - Create and query books with author relationships
- **Real-time GraphQL Playground** for testing queries and mutations

## 🛠️ Technology Stack

- **.NET 8.0**
- **ASP.NET Core**
- **Entity Framework Core 8.0.13**
- **HotChocolate 15.1.8** (GraphQL server)
- **Pomelo.EntityFrameworkCore.MySql 8.0.3**
- **MySQL 8.0**



## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd "GraphQl app"
```

### 2. Database Setup

1. **Install MySQL Server** 
2. **Create Database**:
   ```sql
   CREATE DATABASE GraphQl;
   ```
3. **Update Connection String** in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=127.0.0.1;Port=3306;Database=GraphQl;Uid=your_username;Pwd=your_password;"
     }
   }
   ```

### 3. Run Database Migrations

```bash
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The application will start on `https://localhost:5001` (or `http://localhost:5000`)

### 5. Access GraphQL Playground

Navigate to: `https://localhost:5001/graphql`

## 📚 Data Models

### Author Model
```csharp
public class Author
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<Book> Books { get; set; }
}
```

### Book Model
```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int AuthorId { get; set; }
    public Author Author { get; set; }
}
```

## 🔍 GraphQL Queries

### Get All Authors
```graphql
query {
  getAuthor {
    id
    name
    books {
      id
      title
    }
  }
}
```

### Get Author by Name
```graphql
query {
  getAuthorByName(name: "J.K. Rowling") {
    id
    name
    books {
      id
      title
    }
  }
}
```

### Get All Books with Authors
```graphql
query {
  getBooks {
    id
    title
    author {
      id
      name
    }
  }
}
```

### Get Book by ID
```graphql
query {
  getBookById(id: 1) {
    id
    title
    author {
      id
      name
    }
  }
}
```

## ✏️ GraphQL Mutations

### Add New Author
```graphql
mutation {
  addAuthor(name: "Aws") {
    id
    name
  }
}
```

### Add New Book
```graphql
mutation {
  addBook(title: "The Shining", authorId: 1) {
    id
    title
    author {
      id
      name
    }
  }
}
```

## 🏗️ Project Structure

```
GraphQl app/
├── GraphQl/
│   ├── Query.cs          # GraphQL queries
│   └── Mutation.cs       # GraphQL mutations
├── models/
│   ├── Author.cs         # Author entity model
│   └── Book.cs           # Book entity model
├── DI/
│   └── AddDBContext.cs   # Entity Framework DbContext
├── Migrations/           # EF Core database migrations
├── Program.cs            # Application entry point
├── appsettings.json      # Configuration
└── GraphQl app.csproj    # Project file
```

## 🔧 Configuration

### Database Connection

Update the connection string in `appsettings.json` to match your MySQL setup.

### GraphQL Endpoint
- **GraphQL API**: `/graphql`
- **GraphQL Playground**: `/graphql` (when accessed via browser)

## 🧪 Testing the API

### Using GraphQL Playground

1. Open your browser and navigate to `https://localhost:5001/graphql`
2. Use the interactive playground to test queries and mutations
3. Explore the schema documentation on the right panel

### Example Workflow

1. **Add an Author**:
   ```graphql
   mutation {
     addAuthor(name: "Aws") {
       id
       name
     }
   }
   ```

2. **Add a Book for the Author**:
   ```graphql
   mutation {
     addBook(title: "A Game of Thrones", authorId: 1) {
       id
       title
       author {
         name
       }
     }
   }
   ```

3. **Query All Books with Authors**:
   ```graphql
   query {
     getBooks {
       id
       title
       author {
         id
         name
       }
     }
   }
   ```

## 🚀 Deployment

### Local Development
```bash
dotnet run
```

### Production Build
```bash
dotnet build --configuration Release
dotnet run --configuration Release
```

### Docker (if needed)
```bash
docker build -t graphql-app .
docker run -p 5000:5000 graphql-app
```

## 📝 API Documentation

The GraphQL schema is self-documenting. Use the GraphQL Playground to explore:
- Available queries and mutations
- Input types and return types
- Field descriptions and deprecation notices



