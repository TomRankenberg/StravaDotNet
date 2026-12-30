using Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations;

[DbContext(typeof(DatabaseContext))]
[Migration("20261230090300_EnsureStravaUser")]
public partial class EnsureStravaUser : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO "Users" ("UserId", "Email", "StravaId", "Secret", "AccessToken", "RefreshToken", "AccessTokenExpiresAt")
            VALUES (1, '', 0, '', '', '', '0')
            ON CONFLICT ("UserId") DO NOTHING;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DELETE FROM "Users"
            WHERE "UserId" = 1
              AND "AccessToken" = ''
              AND "RefreshToken" = ''
              AND "AccessTokenExpiresAt" = '0';
            """);
    }
}
