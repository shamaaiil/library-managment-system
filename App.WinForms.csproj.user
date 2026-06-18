using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;

namespace App.Core.Services
{
    // DbBookService implements IBookService using raw ADO.NET (connected model).
    // Follows every pattern from the lectures:
    //   - Microsoft.Data.SqlClient (not deprecated System.Data.SqlClient)
    //   - async / await (OpenAsync, ExecuteReaderAsync, ReadAsync, ExecuteNonQueryAsync)
    //   - SqlParameter everywhere — no string concatenation
    //   - using blocks for connection and reader (connection pooling)
    //   - MapRow() private helper — DRY principle
    //   - Constructor injection for connection string
    //   - Explicit interface implementation
    public class DbBookService : IBookService
    {
        private readonly string _connStr;

        public DbBookService(string connectionString)
        {
            _connStr = connectionString;
        }

        // ── MapRow helper — DRY (called by GetAll, GetById, Search) ──────────
        private static Book MapRow(SqlDataReader r)
        {
            return new Book
            {
                Id           = r["Id"].ToString()!,
                Title        = r["Title"].ToString()!,
                Author       = r["Author"].ToString()!,
                Genre        = Enum.Parse<BookGenre>(r["Genre"].ToString()!),
                ISBN         = r["ISBN"].ToString()!,
                TotalCopies  = Convert.ToInt32(r["TotalCopies"]),
                Available    = Convert.ToInt32(r["Available"]),
                AddedOn      = Convert.ToDateTime(r["AddedOn"])
            };
        }

        // ── GetAllAsync ───────────────────────────────────────────────────────
        async Task<List<Book>> IBookService.GetAllAsync()
        {
            var list = new List<Book>();
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("SELECT * FROM Books ORDER BY Title", conn);
                using (var reader = await cmd.ExecuteReaderAsync())
                    while (await reader.ReadAsync())
                        list.Add(MapRow(reader));
            }
            return list;
        }

        // ── GetByIdAsync ──────────────────────────────────────────────────────
        async Task<Book?> IBookService.GetByIdAsync(string id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("SELECT * FROM Books WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = await cmd.ExecuteReaderAsync())
                    if (await reader.ReadAsync())
                        return MapRow(reader);
            }
            return null;
        }

        // ── AddAsync ─────────────────────────────────────────────────────────
        async Task<Book> IBookService.AddAsync(Book book)
        {
            // Generate ID in code (same pattern as lectures: prefix + GUID slice)
            book.Id = "B-" + Guid.NewGuid().ToString("N")[..6].ToUpper();

            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                const string sql = @"
                    INSERT INTO Books (Id, Title, Author, Genre, ISBN, TotalCopies, Available)
                    VALUES (@Id, @Title, @Author, @Genre, @ISBN, @TotalCopies, @Available)";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id",          book.Id);
                cmd.Parameters.AddWithValue("@Title",       book.Title);
                cmd.Parameters.AddWithValue("@Author",      book.Author);
                cmd.Parameters.AddWithValue("@Genre",       book.Genre.ToString());
                cmd.Parameters.AddWithValue("@ISBN",        book.ISBN);
                cmd.Parameters.AddWithValue("@TotalCopies", book.TotalCopies);
                cmd.Parameters.AddWithValue("@Available",   book.TotalCopies); // all available on add

                await cmd.ExecuteNonQueryAsync();
            }
            return book;
        }

        // ── UpdateAsync ───────────────────────────────────────────────────────
        async Task<bool> IBookService.UpdateAsync(Book book)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                const string sql = @"
                    UPDATE Books
                    SET Title       = @Title,
                        Author      = @Author,
                        Genre       = @Genre,
                        ISBN        = @ISBN,
                        TotalCopies = @TotalCopies,
                        Available   = @Available
                    WHERE Id = @Id";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id",          book.Id);
                cmd.Parameters.AddWithValue("@Title",       book.Title);
                cmd.Parameters.AddWithValue("@Author",      book.Author);
                cmd.Parameters.AddWithValue("@Genre",       book.Genre.ToString());
                cmd.Parameters.AddWithValue("@ISBN",        book.ISBN);
                cmd.Parameters.AddWithValue("@TotalCopies", book.TotalCopies);
                cmd.Parameters.AddWithValue("@Available",   book.Available);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        // ── DeleteAsync ───────────────────────────────────────────────────────
        async Task<bool> IBookService.DeleteAsync(string id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("DELETE FROM Books WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        // ── SearchAsync — dynamic WHERE (from lectures Section 19) ────────────
        async Task<List<Book>> IBookService.SearchAsync(string text, BookGenre? genre)
        {
            var list = new List<Book>();
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();

                // Build SQL dynamically based on which filters are active
                string sql = "SELECT * FROM Books WHERE (Title LIKE @Text OR Author LIKE @Text OR ISBN LIKE @Text)";
                if (genre != null) sql += " AND Genre = @Genre";
                sql += " ORDER BY Title";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Text", "%" + text.Trim() + "%");
                if (genre != null)
                    cmd.Parameters.AddWithValue("@Genre", genre.ToString());

                using (var reader = await cmd.ExecuteReaderAsync())
                    while (await reader.ReadAsync())
                        list.Add(MapRow(reader));
            }
            return list;
        }
    }
}
