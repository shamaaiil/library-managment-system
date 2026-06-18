using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;

namespace App.Core.Services
{
    public class DbMemberService : IMemberService
    {
        private readonly string _connStr;

        public DbMemberService(string connectionString)
        {
            _connStr = connectionString;
        }

        // ── MapRow helper ─────────────────────────────────────────────────────
        private static Member MapRow(SqlDataReader r)
        {
            return new Member
            {
                Id         = r["Id"].ToString()!,
                FullName   = r["FullName"].ToString()!,
                Email      = r["Email"].ToString()!,
                Phone      = r["Phone"].ToString()!,
                MemberType = Enum.Parse<MemberType>(r["MemberType"].ToString()!),
                JoinedOn   = Convert.ToDateTime(r["JoinedOn"]),
                IsActive   = Convert.ToBoolean(r["IsActive"])
            };
        }

        // ── GetAllAsync ───────────────────────────────────────────────────────
        async Task<List<Member>> IMemberService.GetAllAsync()
        {
            var list = new List<Member>();
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("SELECT * FROM Members ORDER BY FullName", conn);
                using (var reader = await cmd.ExecuteReaderAsync())
                    while (await reader.ReadAsync())
                        list.Add(MapRow(reader));
            }
            return list;
        }

        // ── GetByIdAsync ──────────────────────────────────────────────────────
        async Task<Member?> IMemberService.GetByIdAsync(string id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("SELECT * FROM Members WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = await cmd.ExecuteReaderAsync())
                    if (await reader.ReadAsync())
                        return MapRow(reader);
            }
            return null;
        }

        // ── AddAsync ─────────────────────────────────────────────────────────
        async Task<Member> IMemberService.AddAsync(Member member)
        {
            member.Id = "M-" + Guid.NewGuid().ToString("N")[..6].ToUpper();

            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                const string sql = @"
                    INSERT INTO Members (Id, FullName, Email, Phone, MemberType, IsActive)
                    VALUES (@Id, @FullName, @Email, @Phone, @MemberType, @IsActive)";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id",         member.Id);
                cmd.Parameters.AddWithValue("@FullName",   member.FullName);
                cmd.Parameters.AddWithValue("@Email",      member.Email);
                cmd.Parameters.AddWithValue("@Phone",      member.Phone);
                cmd.Parameters.AddWithValue("@MemberType", member.MemberType.ToString());
                cmd.Parameters.AddWithValue("@IsActive",   member.IsActive);

                await cmd.ExecuteNonQueryAsync();
            }
            return member;
        }

        // ── UpdateAsync ───────────────────────────────────────────────────────
        async Task<bool> IMemberService.UpdateAsync(Member member)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                const string sql = @"
                    UPDATE Members
                    SET FullName   = @FullName,
                        Email      = @Email,
                        Phone      = @Phone,
                        MemberType = @MemberType,
                        IsActive   = @IsActive
                    WHERE Id = @Id";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id",         member.Id);
                cmd.Parameters.AddWithValue("@FullName",   member.FullName);
                cmd.Parameters.AddWithValue("@Email",      member.Email);
                cmd.Parameters.AddWithValue("@Phone",      member.Phone);
                cmd.Parameters.AddWithValue("@MemberType", member.MemberType.ToString());
                cmd.Parameters.AddWithValue("@IsActive",   member.IsActive);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        // ── DeleteAsync ───────────────────────────────────────────────────────
        async Task<bool> IMemberService.DeleteAsync(string id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("DELETE FROM Members WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        // ── SearchAsync ───────────────────────────────────────────────────────
        async Task<List<Member>> IMemberService.SearchAsync(string text, MemberType? type)
        {
            var list = new List<Member>();
            using (var conn = new SqlConnection(_connStr))
            {
                await conn.OpenAsync();

                string sql = "SELECT * FROM Members WHERE (FullName LIKE @Text OR Email LIKE @Text OR Phone LIKE @Text)";
                if (type != null) sql += " AND MemberType = @Type";
                sql += " ORDER BY FullName";

                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Text", "%" + text.Trim() + "%");
                if (type != null)
                    cmd.Parameters.AddWithValue("@Type", type.ToString());

                using (var reader = await cmd.ExecuteReaderAsync())
                    while (await reader.ReadAsync())
                        list.Add(MapRow(reader));
            }
            return list;
        }
    }
}
