using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using GraphQl_app.DI;
using GraphQl_app.GraphQl;    




var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AddDBContext>(opt =>
    opt.UseMySql(
      builder.Configuration.GetConnectionString("DefaultConnection"),
      new MySqlServerVersion(new Version(8, 0, 42))
    )
);

builder.Services
       .AddGraphQLServer()
       .AddQueryType<Query>().AddMutationType<Mutation>();

var app = builder.Build();

app.MapGraphQL("/graphql");


app.Run();
