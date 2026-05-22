using BookStoreApi.Models;

namespace BookStoreApi.Data
{
    public static class BookStoreData
    {
        public static List<Author> Authors = new List<Author>()
        {
            new Author
            {
                Id = 1,
                Name = "J.K. Rowling"
            },

            new Author
            {
                Id = 2,
                Name = "Chetan Bhagat"
            }
        };

        public static List<Book> Books = new List<Book>()
        {
            new Book
            {
                Id = 1,
                Title = "Harry Potter",
                PublicationYear = 2001,
                AuthorId = 1
            },

            new Book
            {
                Id = 2,
                Title = "2 States",
                PublicationYear = 2009,
                AuthorId = 2
            }
        };
    }
}