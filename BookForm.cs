using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;

namespace App.Core.Services
{
    public class DbBorrowService : IBorrowService
    {
        private readonly string _connStr;

        public DbBorrowService(string connectionString)
        {
            _connStr = connectionString;
        }

        // ── MapRow — uses JOIN columns from the SELECT ─────────────────────
        private static BorrowRecord MapRow(SqlDataReader r)
        {
            var rec = new BorrowRecord
            {
                Id         = r["Id"].ToString()!,
                BookId     = r["BookId"].ToString()!,
                MemberId   = r["MemberId"].ToString()!,
                BorrowDate = Convert.ToDateTime(r["BorrowDate"]),
                DueDate    = Convert.ToDateTime(r["DueDate"]),
                Status     = Enum.Parse<BorrowStatus>(r["Status"].ToString()!),
                BookTitle  = r["BookTitle"].ToString()!,
                MemberName = r["MemberName"].ToString()!
            };

            // ReturnDate is nullable — check for DBNull before reading
            int returnIdx = r.GetOrdinal("ReturnDate");
            if (!r.IsDBNull(returnIdx))
                rec.ReturnDate = Convert.ToDateTime(r["ReturnDate"]);

            return rec;
        }

        // Shared SQL — JOIN to show BookTitle and MemberName directly
        private const string SelectSQL = @"
            SELECT br.*, b.Title AS BookTitle, m.FullName AS MemberName
            FROM   BorrowRecords br
            JOIN   Books   b ON b.Id = br.BookId
            JOIN   Members m ON m.Id = br.MemberId";

        // ── GetAllAsync ───────────────────────────────────────────────────────
        async Task<List<BorrowRecord>> IBorrowService.GetAllAsync()
        {
            var list = new List<BorrowRecord>();
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand(SelectSQL + " ORDER BY br.BorrowDate DESC", conn);
                using (var reader = await cmd.ExecuteReaderAsync())
                    while (await reader.ReadAsync())
                        list.Add(MapRow(reader));
            }
            return list;
        }

        // ── GetActiveAsync — only Borrowed (and auto-mark Overdue) ────────────
        async Task<List<BorrowRecord>> IBorrowService.GetActiveAsync()
        {
            var list = new List<BorrowRecord>();
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();

                // First, update any overdue records automatically
                var updateCmd = new SqlCommand(@"
                    UPDATE BorrowRecords
                    SET    Status = 'Overdue'
                    WHERE  Status = 'Borrowed' AND DueDate < GETDATE()", conn);
                await updateCmd.ExecuteNonQueryAsync();

                // Then fetch active (Borrowed + Overdue)
                var cmd = new SqlCommand(
                    SelectSQL + " WHERE br.Status IN ('Borrowed','Overdue') ORDER BY br.DueDate", conn);
                using (var reader = await cmd.ExecuteReaderAsync())
                    while (await reader.ReadAsync())
                        list.Add(MapRow(reader));
            }
            return list;
        }

        // ── BorrowAsync ───────────────────────────────────────────────────────
        async Task<BorrowRecord> IBorrowService.BorrowAsync(string bookId, string memberId, int daysToReturn)
        {
            var record = new BorrowRecord
            {
                Id         = "R-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
                BookId     = bookId,
                MemberId   = memberId,
                BorrowDate = DateTime.Now,
                DueDate    = DateTime.Now.AddDays(daysToReturn),
                Status     = BorrowStatus.Borrowed
            };

            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();

                // Check availability before borrowing
                var checkCmd = new SqlCommand(
                    "SELECT Available FROM Books WHERE Id = @BookId", conn);
                checkCmd.Parameters.AddWithValue("@BookId", bookId);
                var available = (int)(await checkCmd.ExecuteScalarAsync())!;

                if (available <= 0)
                    throw new InvalidOperationException("No copies of this book are currently available.");

                // Insert the borrow record
                const string insertSql = @"
                    INSERT INTO BorrowRecords (Id, BookId, MemberId, BorrowDate, DueDate, Status)
                    VALUES (@Id, @BookId, @MemberId, @BorrowDate, @DueDate, @Status)";

                var cmd = new SqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("@Id",         record.Id);
                cmd.Parameters.AddWithValue("@BookId",     record.BookId);
                cmd.Parameters.AddWithValue("@MemberId",   record.MemberId);
                cmd.Parameters.AddWithValue("@BorrowDate", record.BorrowDate);
                cmd.Parameters.AddWithValue("@DueDate",    record.DueDate);
                cmd.Parameters.AddWithValue("@Status",     record.Status.ToString());
                await cmd.ExecuteNonQueryAsync();

                // Decrement available copies
                var decrCmd = new SqlCommand(
                    "UPDATE Books SET Available = Available - 1 WHERE Id = @BookId", conn);
                decrCmd.Parameters.AddWithValue("@BookId", bookId);
                await decrCmd.ExecuteNonQueryAsync();
            }
            return record;
        }

        // ── ReturnAsync ───────────────────────────────────────────────────────
        async Task<bool> IBorrowService.ReturnAsync(string borrowId)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();

                // Get the BookId first so we can increment Available
                var getCmd = new SqlCommand(
                    "SELECT BookId FROM BorrowRecords WHERE Id = @Id AND Status != 'Returned'", conn);
                getCmd.Parameters.AddWithValue("@Id", borrowId);
                var bookIdObj = await getCmd.ExecuteScalarAsync();

                if (bookIdObj == null) return false; // already returned or not found

                string bookId = bookIdObj.ToString()!;

                // Mark as returned
                var retCmd = new SqlCommand(@"
                    UPDATE BorrowRecords
                    SET Status = 'Returned', ReturnDate = GETDATE()
                    WHERE Id = @Id", conn);
                retCmd.Parameters.AddWithValue("@Id", borrowId);
                await retCmd.ExecuteNonQueryAsync();

                // Increment available copies
                var incrCmd = new SqlCommand(
                    "UPDATE Books SET Available = Available + 1 WHERE Id = @BookId", conn);
                incrCmd.Parameters.AddWithValue("@BookId", bookId);
                await incrCmd.ExecuteNonQueryAsync();

                return true;
            }
        }

        // ── SearchAsync ───────────────────────────────────────────────────────
        async Task<List<BorrowRecord>> IBorrowService.SearchAsync(string text)
        {
            var list = new List<BorrowRecord>();
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                string sql = SelectSQL +
                    " WHERE b.Title LIKE @Text OR m.FullName LIKE @Text" +
                    " ORDER BY br.BorrowDate DESC";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Text", "%" + text.Trim() + "%");

                using (var reader = await cmd.ExecuteReaderAsync())
                    while (await reader.ReadAsync())
                        list.Add(MapRow(reader));
            }
            return list;
        }
    }
}
