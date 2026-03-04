// https://www.c-sharpcorner.com/article/working-with-graphql-api-in-net-8-using-hotchocolate/

using GraphQLApi;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddSingleton<BookRepository>();
// Add GraphQL service support
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddFiltering()
    .AddSorting();

var app = builder.Build();

//app.MapGet("/", () => "Hello World!");
// Configure the HTTP request pipeline
app.MapGraphQL();

app.Run();
