using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetGuardian.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    avatar_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    area = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    suspended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    suspension_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    average_rating = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: false),
                    review_count = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_profiles", x => x.id);
                    table.CheckConstraint("ck_profiles_average_rating", "average_rating BETWEEN 0 AND 5");
                    table.CheckConstraint("ck_profiles_review_count", "review_count >= 0");
                });

            migrationBuilder.CreateTable(
                name: "caregiver_profiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    bio = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    years_of_experience = table.Column<int>(type: "integer", nullable: false),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    area = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    latitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true),
                    time_zone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    verification_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_caregiver_profiles", x => x.id);
                    table.CheckConstraint("ck_caregiver_profiles_latitude", "latitude IS NULL OR latitude BETWEEN -90 AND 90");
                    table.CheckConstraint("ck_caregiver_profiles_longitude", "longitude IS NULL OR longitude BETWEEN -180 AND 180");
                    table.CheckConstraint("ck_caregiver_profiles_years_of_experience", "years_of_experience BETWEEN 0 AND 80");
                    table.ForeignKey(
                        name: "fk_caregiver_profiles_profiles_id",
                        column: x => x.id,
                        principalTable: "profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    species = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    breed = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    sex = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    date_of_birth = table.Column<DateOnly>(type: "date", nullable: true),
                    weight_kg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    photo_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_vaccinated = table.Column<bool>(type: "boolean", nullable: false),
                    medical_notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    behavior_notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pets", x => x.id);
                    table.CheckConstraint("ck_pets_weight_kg", "weight_kg IS NULL OR weight_kg > 0");
                    table.ForeignKey(
                        name: "fk_pets_profiles_owner_id",
                        column: x => x.owner_id,
                        principalTable: "profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "caregiver_availability",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    caregiver_id = table.Column<Guid>(type: "uuid", nullable: false),
                    day_of_week = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_caregiver_availability", x => x.id);
                    table.CheckConstraint("ck_caregiver_availability_time_range", "end_time > start_time");
                    table.ForeignKey(
                        name: "fk_caregiver_availability_caregiver_profiles_caregiver_id",
                        column: x => x.caregiver_id,
                        principalTable: "caregiver_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "caregiver_services",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    caregiver_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    price_unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_caregiver_services", x => x.id);
                    table.CheckConstraint("ck_caregiver_services_price", "price >= 0");
                    table.ForeignKey(
                        name: "fk_caregiver_services_caregiver_profiles_caregiver_id",
                        column: x => x.caregiver_id,
                        principalTable: "caregiver_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "caregiver_time_off",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    caregiver_id = table.Column<Guid>(type: "uuid", nullable: false),
                    starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_caregiver_time_off", x => x.id);
                    table.CheckConstraint("ck_caregiver_time_off_range", "ends_at > starts_at");
                    table.ForeignKey(
                        name: "fk_caregiver_time_off_caregiver_profiles_caregiver_id",
                        column: x => x.caregiver_id,
                        principalTable: "caregiver_profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_caregiver_availability_caregiver_id_day_of_week",
                table: "caregiver_availability",
                columns: new[] { "caregiver_id", "day_of_week" });

            migrationBuilder.CreateIndex(
                name: "ix_caregiver_profiles_city_verification_status",
                table: "caregiver_profiles",
                columns: new[] { "city", "verification_status" });

            migrationBuilder.CreateIndex(
                name: "ix_caregiver_services_caregiver_id_service_type",
                table: "caregiver_services",
                columns: new[] { "caregiver_id", "service_type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_caregiver_services_service_type_price",
                table: "caregiver_services",
                columns: new[] { "service_type", "price" });

            migrationBuilder.CreateIndex(
                name: "ix_caregiver_time_off_caregiver_id_starts_at",
                table: "caregiver_time_off",
                columns: new[] { "caregiver_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ix_pets_owner_id",
                table: "pets",
                column: "owner_id");

            migrationBuilder.CreateIndex(
                name: "ix_profiles_email",
                table: "profiles",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_profiles_role",
                table: "profiles",
                column: "role");
                    // Supabase exposes the public schema through its Data API.
            // RLS enabled with NO policies = deny all access via anon/authenticated keys.
            // Our API connects as the table owner (postgres), which bypasses RLS.
            migrationBuilder.Sql("ALTER TABLE public.profiles ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE public.pets ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE public.caregiver_profiles ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE public.caregiver_services ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE public.caregiver_availability ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE public.caregiver_time_off ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE public.\"__EFMigrationsHistory\" ENABLE ROW LEVEL SECURITY;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "caregiver_availability");

            migrationBuilder.DropTable(
                name: "caregiver_services");

            migrationBuilder.DropTable(
                name: "caregiver_time_off");

            migrationBuilder.DropTable(
                name: "pets");

            migrationBuilder.DropTable(
                name: "caregiver_profiles");

            migrationBuilder.DropTable(
                name: "profiles");
        }
    }
}
