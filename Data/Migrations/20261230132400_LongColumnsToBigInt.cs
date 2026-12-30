using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations;

/// <inheritdoc />
public partial class _20261230132400_LongColumnsToBigInt : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        DropLongColumnForeignKeys(migrationBuilder);

        migrationBuilder.Sql("""
            ALTER TABLE "Activities"
                ALTER COLUMN "Id" TYPE bigint USING "Id"::bigint,
                ALTER COLUMN "AthleteId" TYPE bigint USING "AthleteId"::bigint,
                ALTER COLUMN "UploadId" TYPE bigint USING "UploadId"::bigint;
            ALTER TABLE "MetaAthletes" ALTER COLUMN "Id" TYPE bigint USING "Id"::bigint;
            ALTER TABLE "MetaActivity" ALTER COLUMN "Id" TYPE bigint USING "Id"::bigint;
            ALTER TABLE "Lap"
                ALTER COLUMN "Id" TYPE bigint USING "Id"::bigint,
                ALTER COLUMN "DetailedActivityId" TYPE bigint USING "DetailedActivityId"::bigint;
            ALTER TABLE "SegmentEfforts"
                ALTER COLUMN "Id" TYPE bigint USING "Id"::bigint,
                ALTER COLUMN "ActivityId" TYPE bigint USING "ActivityId"::bigint,
                ALTER COLUMN "SegmentId" TYPE bigint USING "SegmentId"::bigint;
            ALTER TABLE "Streams"
                ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint,
                ALTER COLUMN "ActivityId" TYPE bigint USING "ActivityId"::bigint;
            ALTER TABLE "Segments" ALTER COLUMN "Id" TYPE bigint USING "Id"::bigint;
            ALTER TABLE "PolylineMaps" ALTER COLUMN "ActivityId" TYPE bigint USING "ActivityId"::bigint;
            ALTER TABLE "AltitudeStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "CadenceStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "DistanceStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "HeartrateStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "LatLngStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "MovingStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "PowerStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "SmoothGradeStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "SmoothVelocityStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "TemperatureStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            ALTER TABLE "TimeStreams" ALTER COLUMN "StreamSetId" TYPE bigint USING "StreamSetId"::bigint;
            """);

        AddLongColumnForeignKeys(migrationBuilder);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        DropLongColumnForeignKeys(migrationBuilder);

        migrationBuilder.Sql("""
            ALTER TABLE "Activities"
                ALTER COLUMN "Id" TYPE integer USING "Id"::integer,
                ALTER COLUMN "AthleteId" TYPE integer USING "AthleteId"::integer,
                ALTER COLUMN "UploadId" TYPE integer USING "UploadId"::integer;
            ALTER TABLE "MetaAthletes" ALTER COLUMN "Id" TYPE integer USING "Id"::integer;
            ALTER TABLE "MetaActivity" ALTER COLUMN "Id" TYPE integer USING "Id"::integer;
            ALTER TABLE "Lap"
                ALTER COLUMN "Id" TYPE integer USING "Id"::integer,
                ALTER COLUMN "DetailedActivityId" TYPE integer USING "DetailedActivityId"::integer;
            ALTER TABLE "SegmentEfforts"
                ALTER COLUMN "Id" TYPE integer USING "Id"::integer,
                ALTER COLUMN "ActivityId" TYPE integer USING "ActivityId"::integer,
                ALTER COLUMN "SegmentId" TYPE integer USING "SegmentId"::integer;
            ALTER TABLE "Streams"
                ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer,
                ALTER COLUMN "ActivityId" TYPE integer USING "ActivityId"::integer;
            ALTER TABLE "Segments" ALTER COLUMN "Id" TYPE integer USING "Id"::integer;
            ALTER TABLE "PolylineMaps" ALTER COLUMN "ActivityId" TYPE integer USING "ActivityId"::integer;
            ALTER TABLE "AltitudeStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "CadenceStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "DistanceStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "HeartrateStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "LatLngStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "MovingStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "PowerStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "SmoothGradeStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "SmoothVelocityStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "TemperatureStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            ALTER TABLE "TimeStreams" ALTER COLUMN "StreamSetId" TYPE integer USING "StreamSetId"::integer;
            """);

        AddLongColumnForeignKeys(migrationBuilder);
    }

    private static void DropLongColumnForeignKeys(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Activities" DROP CONSTRAINT "FK_Activities_MetaAthletes_AthleteId";
            ALTER TABLE "Lap" DROP CONSTRAINT "FK_Lap_Activities_DetailedActivityId";
            ALTER TABLE "SegmentEfforts" DROP CONSTRAINT "FK_SegmentEfforts_Activities_ActivityId";
            ALTER TABLE "SegmentEfforts" DROP CONSTRAINT "FK_SegmentEfforts_Segments_SegmentId";
            ALTER TABLE "Streams" DROP CONSTRAINT "FK_Streams_Activities_ActivityId";
            ALTER TABLE "SummaryPRSegmentEffort" DROP CONSTRAINT "FK_SummaryPRSegmentEffort_Segments_SummarySegmentId";
            ALTER TABLE "SummarySegmentEffort" DROP CONSTRAINT "FK_SummarySegmentEffort_Segments_SummarySegmentId";
            ALTER TABLE "AltitudeStreams" DROP CONSTRAINT "FK_AltitudeStreams_Streams_StreamSetId";
            ALTER TABLE "AltitudeStreams" DROP CONSTRAINT "FK_AltitudeStreams_Streams_StreamSetId1";
            ALTER TABLE "CadenceStreams" DROP CONSTRAINT "FK_CadenceStreams_Streams_StreamSetId";
            ALTER TABLE "CadenceStreams" DROP CONSTRAINT "FK_CadenceStreams_Streams_StreamSetId1";
            ALTER TABLE "DistanceStreams" DROP CONSTRAINT "FK_DistanceStreams_Streams_StreamSetId";
            ALTER TABLE "DistanceStreams" DROP CONSTRAINT "FK_DistanceStreams_Streams_StreamSetId1";
            ALTER TABLE "HeartrateStreams" DROP CONSTRAINT "FK_HeartrateStreams_Streams_StreamSetId";
            ALTER TABLE "HeartrateStreams" DROP CONSTRAINT "FK_HeartrateStreams_Streams_StreamSetId1";
            ALTER TABLE "LatLngStreams" DROP CONSTRAINT "FK_LatLngStreams_Streams_StreamSetId";
            ALTER TABLE "LatLngStreams" DROP CONSTRAINT "FK_LatLngStreams_Streams_StreamSetId1";
            ALTER TABLE "MovingStreams" DROP CONSTRAINT "FK_MovingStreams_Streams_StreamSetId";
            ALTER TABLE "MovingStreams" DROP CONSTRAINT "FK_MovingStreams_Streams_StreamSetId1";
            ALTER TABLE "PowerStreams" DROP CONSTRAINT "FK_PowerStreams_Streams_StreamSetId";
            ALTER TABLE "PowerStreams" DROP CONSTRAINT "FK_PowerStreams_Streams_StreamSetId1";
            ALTER TABLE "SmoothGradeStreams" DROP CONSTRAINT "FK_SmoothGradeStreams_Streams_StreamSetId";
            ALTER TABLE "SmoothGradeStreams" DROP CONSTRAINT "FK_SmoothGradeStreams_Streams_StreamSetId1";
            ALTER TABLE "SmoothVelocityStreams" DROP CONSTRAINT "FK_SmoothVelocityStreams_Streams_StreamSetId";
            ALTER TABLE "SmoothVelocityStreams" DROP CONSTRAINT "FK_SmoothVelocityStreams_Streams_StreamSetId1";
            ALTER TABLE "TemperatureStreams" DROP CONSTRAINT "FK_TemperatureStreams_Streams_StreamSetId";
            ALTER TABLE "TemperatureStreams" DROP CONSTRAINT "FK_TemperatureStreams_Streams_StreamSetId1";
            ALTER TABLE "TimeStreams" DROP CONSTRAINT "FK_TimeStreams_Streams_StreamSetId";
            ALTER TABLE "TimeStreams" DROP CONSTRAINT "FK_TimeStreams_Streams_StreamSetId1";
            """);
    }

    private static void AddLongColumnForeignKeys(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Activities" ADD CONSTRAINT "FK_Activities_MetaAthletes_AthleteId"
                FOREIGN KEY ("AthleteId") REFERENCES "MetaAthletes" ("Id") ON DELETE CASCADE;
            ALTER TABLE "Lap" ADD CONSTRAINT "FK_Lap_Activities_DetailedActivityId"
                FOREIGN KEY ("DetailedActivityId") REFERENCES "Activities" ("Id") ON DELETE CASCADE;
            ALTER TABLE "SegmentEfforts" ADD CONSTRAINT "FK_SegmentEfforts_Activities_ActivityId"
                FOREIGN KEY ("ActivityId") REFERENCES "Activities" ("Id");
            ALTER TABLE "SegmentEfforts" ADD CONSTRAINT "FK_SegmentEfforts_Segments_SegmentId"
                FOREIGN KEY ("SegmentId") REFERENCES "Segments" ("Id");
            ALTER TABLE "Streams" ADD CONSTRAINT "FK_Streams_Activities_ActivityId"
                FOREIGN KEY ("ActivityId") REFERENCES "Activities" ("Id");
            ALTER TABLE "SummaryPRSegmentEffort" ADD CONSTRAINT "FK_SummaryPRSegmentEffort_Segments_SummarySegmentId"
                FOREIGN KEY ("SummarySegmentId") REFERENCES "Segments" ("Id") ON DELETE CASCADE;
            ALTER TABLE "SummarySegmentEffort" ADD CONSTRAINT "FK_SummarySegmentEffort_Segments_SummarySegmentId"
                FOREIGN KEY ("SummarySegmentId") REFERENCES "Segments" ("Id") ON DELETE CASCADE;
            ALTER TABLE "AltitudeStreams" ADD CONSTRAINT "FK_AltitudeStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "AltitudeStreams" ADD CONSTRAINT "FK_AltitudeStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "CadenceStreams" ADD CONSTRAINT "FK_CadenceStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "CadenceStreams" ADD CONSTRAINT "FK_CadenceStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "DistanceStreams" ADD CONSTRAINT "FK_DistanceStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "DistanceStreams" ADD CONSTRAINT "FK_DistanceStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "HeartrateStreams" ADD CONSTRAINT "FK_HeartrateStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "HeartrateStreams" ADD CONSTRAINT "FK_HeartrateStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "LatLngStreams" ADD CONSTRAINT "FK_LatLngStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "LatLngStreams" ADD CONSTRAINT "FK_LatLngStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "MovingStreams" ADD CONSTRAINT "FK_MovingStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "MovingStreams" ADD CONSTRAINT "FK_MovingStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "PowerStreams" ADD CONSTRAINT "FK_PowerStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "PowerStreams" ADD CONSTRAINT "FK_PowerStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "SmoothGradeStreams" ADD CONSTRAINT "FK_SmoothGradeStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "SmoothGradeStreams" ADD CONSTRAINT "FK_SmoothGradeStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "SmoothVelocityStreams" ADD CONSTRAINT "FK_SmoothVelocityStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "SmoothVelocityStreams" ADD CONSTRAINT "FK_SmoothVelocityStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "TemperatureStreams" ADD CONSTRAINT "FK_TemperatureStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "TemperatureStreams" ADD CONSTRAINT "FK_TemperatureStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "TimeStreams" ADD CONSTRAINT "FK_TimeStreams_Streams_StreamSetId"
                FOREIGN KEY ("StreamSetId") REFERENCES "Streams" ("StreamSetId");
            ALTER TABLE "TimeStreams" ADD CONSTRAINT "FK_TimeStreams_Streams_StreamSetId1"
                FOREIGN KEY ("StreamSetId1") REFERENCES "Streams" ("StreamSetId");
            """);
    }
}
