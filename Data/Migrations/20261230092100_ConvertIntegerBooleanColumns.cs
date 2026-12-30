using Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations;

[DbContext(typeof(DatabaseContext))]
[Migration("20261230092100_ConvertIntegerBooleanColumns")]
public partial class ConvertIntegerBooleanColumns : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Activities"
                ALTER COLUMN "Trainer" TYPE boolean USING ("Trainer" <> 0),
                ALTER COLUMN "Commute" TYPE boolean USING ("Commute" <> 0),
                ALTER COLUMN "Manual" TYPE boolean USING ("Manual" <> 0),
                ALTER COLUMN "_Private" TYPE boolean USING ("_Private" <> 0),
                ALTER COLUMN "Flagged" TYPE boolean USING ("Flagged" <> 0),
                ALTER COLUMN "HasKudoed" TYPE boolean USING ("HasKudoed" <> 0),
                ALTER COLUMN "DeviceWatts" TYPE boolean USING ("DeviceWatts" <> 0);

            ALTER TABLE "SegmentEfforts"
                ALTER COLUMN "IsKom" TYPE boolean USING ("IsKom" <> 0),
                ALTER COLUMN "DeviceWatts" TYPE boolean USING ("DeviceWatts" <> 0),
                ALTER COLUMN "Hidden" TYPE boolean USING ("Hidden" <> 0);

            ALTER TABLE "Segments"
                ALTER COLUMN "_Private" TYPE boolean USING ("_Private" <> 0);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Activities"
                ALTER COLUMN "Trainer" TYPE integer USING (CASE WHEN "Trainer" IS NULL THEN NULL WHEN "Trainer" THEN 1 ELSE 0 END),
                ALTER COLUMN "Commute" TYPE integer USING (CASE WHEN "Commute" IS NULL THEN NULL WHEN "Commute" THEN 1 ELSE 0 END),
                ALTER COLUMN "Manual" TYPE integer USING (CASE WHEN "Manual" IS NULL THEN NULL WHEN "Manual" THEN 1 ELSE 0 END),
                ALTER COLUMN "_Private" TYPE integer USING (CASE WHEN "_Private" IS NULL THEN NULL WHEN "_Private" THEN 1 ELSE 0 END),
                ALTER COLUMN "Flagged" TYPE integer USING (CASE WHEN "Flagged" IS NULL THEN NULL WHEN "Flagged" THEN 1 ELSE 0 END),
                ALTER COLUMN "HasKudoed" TYPE integer USING (CASE WHEN "HasKudoed" IS NULL THEN NULL WHEN "HasKudoed" THEN 1 ELSE 0 END),
                ALTER COLUMN "DeviceWatts" TYPE integer USING (CASE WHEN "DeviceWatts" IS NULL THEN NULL WHEN "DeviceWatts" THEN 1 ELSE 0 END);

            ALTER TABLE "SegmentEfforts"
                ALTER COLUMN "IsKom" TYPE integer USING (CASE WHEN "IsKom" IS NULL THEN NULL WHEN "IsKom" THEN 1 ELSE 0 END),
                ALTER COLUMN "DeviceWatts" TYPE integer USING (CASE WHEN "DeviceWatts" IS NULL THEN NULL WHEN "DeviceWatts" THEN 1 ELSE 0 END),
                ALTER COLUMN "Hidden" TYPE integer USING (CASE WHEN "Hidden" IS NULL THEN NULL WHEN "Hidden" THEN 1 ELSE 0 END);

            ALTER TABLE "Segments"
                ALTER COLUMN "_Private" TYPE integer USING (CASE WHEN "_Private" IS NULL THEN NULL WHEN "_Private" THEN 1 ELSE 0 END);
            """);
    }
}
