using System.Data;
using System.Globalization;
using KlaviyoTest.Infrastructure;
using KlaviyoTest.Klaviyo.Models;
using Microsoft.Data.SqlClient;

namespace KlaviyoTest.Klaviyo.Mappers;

public class KlaviyoMemberMapper : IKlaviyoMemberMapper
{
    private readonly ITenantConnectionResolver _connectionResolver;

    public KlaviyoMemberMapper(ITenantConnectionResolver connectionResolver)
    {
        _connectionResolver = connectionResolver;
    }

    public async Task<KlaviyoMember> GetMemberAsync(int connectionId, int memberId)
    {
        var connectionString = _connectionResolver.GetConnectionString(connectionId);

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                m.FirstName,
                m.LastName,
                m.PhoneNumber,
                m.BirthDate,
                m.City,
                m.Country,
                m.LoyaltyPoints,
                m.EnrolledAt,
                me.EmailAddress
            FROM [dbo].[Member] m
            OUTER APPLY (
                SELECT TOP 1 e.EmailAddress
                FROM [dbo].[MemberEmail] e
                WHERE e.MemberId = m.MemberId
                ORDER BY
                    CASE WHEN e.MemberEmailId = m.MainEmailAddressId THEN 0 ELSE 1 END,
                    e.MemberEmailId
            ) me
            WHERE m.MemberId = @MemberId;
            """;

        command.Parameters.Add(new SqlParameter("@MemberId", SqlDbType.Int)
        {
            Value = memberId
        });

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            throw new KeyNotFoundException($"Member with id {memberId} was not found.");
        }

        return new KlaviyoMember
        {
            Data = new KlaviyoMemberData
            {
                Type = "profile",
                Attributes = new KlaviyoMemberAttributes
                {
                    Email = GetString(reader, "EmailAddress") ?? string.Empty,
                    FirstName = GetString(reader, "FirstName") ?? string.Empty,
                    LastName = GetString(reader, "LastName") ?? string.Empty,
                    PhoneNumber = GetString(reader, "PhoneNumber"),
                    Birthday = GetDate(reader, "BirthDate")?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Location = new KlaviyoMemberLocation
                    {
                        City = GetString(reader, "City"),
                        Country = GetString(reader, "Country")
                    },
                    Properties = new KlaviyoMemberProperties
                    {
                        LoyaltyPoints = GetInt(reader, "LoyaltyPoints"),
                        EnrolledAt = FormatUtcDateTime(GetDate(reader, "EnrolledAt")!.Value)
                    }
                }
            }
        };
    }

    private static string? GetString(SqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static DateTime? GetDate(SqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
    }

    private static int GetInt(SqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        return reader.GetInt32(ordinal);
    }

    private static string FormatUtcDateTime(DateTime value)
    {
        var utcValue = value.Kind == DateTimeKind.Utc
            ? value
            : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        return utcValue.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
    }
}