using Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations;

[DbContext(typeof(DatabaseContext))]
[Migration("20261230150500_ConvertLegacyTextDateColumnsToTimestamptz")]
public partial class ConvertLegacyTextDateColumnsToTimestamptz : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Activities"
                ALTER COLUMN "StartDate" TYPE timestamp with time zone USING NULLIF(BTRIM("StartDate"), '')::timestamp with time zone,
                ALTER COLUMN "StartDateLocal" TYPE timestamp with time zone USING NULLIF(BTRIM("StartDateLocal"), '')::timestamp with time zone;

            ALTER TABLE "Lap"
                ALTER COLUMN "StartDate" TYPE timestamp with time zone USING NULLIF(BTRIM("StartDate"), '')::timestamp with time zone,
                ALTER COLUMN "StartDateLocal" TYPE timestamp with time zone USING NULLIF(BTRIM("StartDateLocal"), '')::timestamp with time zone;

            ALTER TABLE "SegmentEfforts"
                ALTER COLUMN "StartDate" TYPE timestamp with time zone USING NULLIF(BTRIM("StartDate"), '')::timestamp with time zone,
                ALTER COLUMN "StartDateLocal" TYPE timestamp with time zone USING NULLIF(BTRIM("StartDateLocal"), '')::timestamp with time zone;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Activities"
                ALTER COLUMN "StartDate" TYPE text USING "StartDate"::text,
                ALTER COLUMN "StartDateLocal" TYPE text USING "StartDateLocal"::text;

            ALTER TABLE "Lap"
                ALTER COLUMN "StartDate" TYPE text USING "StartDate"::text,
                ALTER COLUMN "StartDateLocal" TYPE text USING "StartDateLocal"::text;

            ALTER TABLE "SegmentEfforts"
                ALTER COLUMN "StartDate" TYPE text USING "StartDate"::text,
                ALTER COLUMN "StartDateLocal" TYPE text USING "StartDateLocal"::text;
            """);
    }
}
