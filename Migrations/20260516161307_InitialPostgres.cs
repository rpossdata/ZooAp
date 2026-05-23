using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ZooAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "Animals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    Mass = table.Column<double>(type: "double precision", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Unit = table.Column<string>(type: "text", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Action = table.Column<string>(type: "text", nullable: false),
                    EntityType = table.Column<string>(type: "text", nullable: false),
                    EntityName = table.Column<string>(type: "text", nullable: true),
                    Details = table.Column<string>(type: "text", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Farms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Farms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Parcels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ParcelNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RegionName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Geometry = table.Column<Polygon>(type: "geometry(Polygon,4326)", nullable: false),
                    AreaHa = table.Column<double>(type: "double precision", precision: 12, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parcels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    AvatarData = table.Column<string>(type: "text", nullable: true),
                    PendingAvatarData = table.Column<string>(type: "text", nullable: true),
                    CanAdd = table.Column<bool>(type: "boolean", nullable: false),
                    CanEdit = table.Column<bool>(type: "boolean", nullable: false),
                    CanDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FarmParcels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FarmId = table.Column<int>(type: "integer", nullable: false),
                    ParcelId = table.Column<int>(type: "integer", nullable: false),
                    CropType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FarmParcels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FarmParcels_Farms_FarmId",
                        column: x => x.FarmId,
                        principalTable: "Farms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FarmParcels_Parcels_ParcelId",
                        column: x => x.ParcelId,
                        principalTable: "Parcels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Animals",
                columns: new[] { "Id", "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[,]
                {
                    { 1, "Bydło", 620.0, "Krowa mleczna", "Rasa holsztyńska, średnia produkcja 28 l/dzień", 14, "szt." },
                    { 2, "Bydło", 900.0, "Byk rozpłodowy", "Limousin, 3 lata", 1, "szt." },
                    { 3, "Bydło", 85.0, "Cielę", "Urodziny wiosna 2025", 6, "szt." },
                    { 4, "Trzoda chlewna", 230.0, "Locha hodowlana", "Rasa wielka biała", 8, "szt." },
                    { 5, "Trzoda chlewna", 310.0, "Knur", "Pietrain", 1, "szt." },
                    { 6, "Trzoda chlewna", 12.0, "Prosię", "Odchów wiosenny", 42, "szt." },
                    { 7, "Drób", 2.5, "Kura niośka", "Rasa Isa Brown, produkcja jaj", 350, "szt." },
                    { 8, "Drób", 3.2000000000000002, "Kogut", "Stado reprodukcyjne", 5, "szt." },
                    { 9, "Drób", 12.0, "Indyk", "Na ubój jesień 2025", 40, "szt." },
                    { 10, "Drób", 3.7999999999999998, "Kaczka", "Rasa Pekin", 25, "szt." },
                    { 11, "Sprzęt", 5200.0, "Ciągnik John Deere", "6130R, rok 2021, przegląd IV 2025", 2, "szt." },
                    { 12, "Sprzęt", 14000.0, "Kombajn zbożowy", "Claas Lexion 6700, rok 2020", 1, "szt." },
                    { 13, "Sprzęt", 2800.0, "Przyczepa rolnicza", "Ładowność 12 t", 3, "szt." },
                    { 14, "Sprzęt", 1100.0, "Pług 5-skibowy", "Lemken Europal 8", 1, "szt." },
                    { 15, "Sprzęt", 850.0, "Opryskiwacz polowy", "Bellon 2400 l, szerokość 18 m", 1, "szt." },
                    { 16, "Sprzęt", 950.0, "Agregat uprawowy", "Szerokość robocza 4 m", 1, "szt." },
                    { 17, "Uprawy", 0.0, "Pszenica ozima", "Zbiory 2024, wilgotność 14%", 8500, "kg" },
                    { 18, "Uprawy", 0.0, "Kukurydza", "Na kiszonkę i ziarno", 12000, "kg" },
                    { 19, "Uprawy", 0.0, "Rzepak ozimy", "Odmiana Hybrirock", 3200, "kg" },
                    { 20, "Uprawy", 0.0, "Buraki cukrowe", "Kontrakt z cukrownią", 45, "t" },
                    { 21, "Uprawy", 0.0, "Ziemniaki jadalne", "Odmiana Denar", 6000, "kg" },
                    { 22, "Pasza", 0.0, "Pasza treściwa bydło", "18% białka", 3500, "kg" },
                    { 23, "Pasza", 0.0, "Siano łąkowe", "Bele okrągłe, zbiory 2024", 120, "bele" },
                    { 24, "Pasza", 0.0, "Kiszonka kukurydziana", "Pryzma zakiszona IX 2024", 80, "t" },
                    { 25, "Pasza", 0.0, "Otręby pszenne", "Dla loch i prosiąt", 1200, "kg" },
                    { 26, "Pasza", 0.0, "Mieszanka mineralna", "Dla krów mlecznych", 500, "kg" },
                    { 27, "Nawóz", 0.0, "Nawóz NPK 15-15-15", "Wiosenne nawożenie zbóż", 5000, "kg" },
                    { 28, "Nawóz", 0.0, "Mocznik 46%", "Nawożenie azotowe", 2000, "kg" },
                    { 29, "Nawóz", 0.0, "Siarczan amonu", "Rzepak ozimy", 1500, "kg" },
                    { 30, "Nawóz", 0.0, "Wapno nawozowe", "Odkwaszanie gleby, pH 5.8", 8, "t" },
                    { 31, "Środki ochrony", 0.0, "Herbicyd Mustang", "Zwalczanie chwastów dwuliściennych", 30, "l" },
                    { 32, "Środki ochrony", 0.0, "Fungicyd Tilt 250 EC", "Ochrona pszenicy przed chorobami", 15, "l" },
                    { 33, "Środki ochrony", 0.0, "Insektycyd Decis", "Zwalczanie mszyc i szkodników", 8, "l" },
                    { 34, "Środki ochrony", 0.0, "Zaprawiacz nasienny", "Ochrona przed zgorzelą", 12, "l" },
                    { 35, "Produkty zwierzęce", 0.0, "Mleko surowe", "Dzienny skup, sprzedaż do mleczarni", 4200, "l" },
                    { 36, "Produkty zwierzęce", 0.0, "Jaja konsumpcyjne", "Klasa A, tygodniowy zapas", 2100, "szt." },
                    { 37, "Produkty zwierzęce", 0.0, "Obornik", "Do nawożenia pól, kompostowanie", 25, "t" }
                });

            migrationBuilder.InsertData(
                table: "Farms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Gospodarstwo Kowalskich" },
                    { 2, "Gospodarstwo Nowaków" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AvatarData", "CanAdd", "CanDelete", "CanEdit", "PasswordHash", "PendingAvatarData", "Role", "Username" },
                values: new object[,]
                {
                    { 1, null, false, false, false, "$2a$11$cCAzDZXvXg.hOAsj2NBSuuS/trZgjH.pvORQ9vJcyDq6L/VEIaNZ6", null, "Wlasciciel", "admin" },
                    { 2, null, false, false, false, "$2a$11$By903Tf5UL.Cm5Ywh9fpkOYNKAVlwsZR0Xgvhcn0NFXmg5.tzUp7C", null, "Lekarz", "doktor" },
                    { 3, null, false, false, false, "$2a$11$EqKgjVN/CPmHcGpojGCYUudsx/eFUf6CbuxXJTfQ0LRn5HBsBouL2", null, "Pracownik", "pracownik" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FarmParcels_FarmId_ParcelId",
                table: "FarmParcels",
                columns: new[] { "FarmId", "ParcelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FarmParcels_ParcelId",
                table: "FarmParcels",
                column: "ParcelId");

            migrationBuilder.CreateIndex(
                name: "IX_Parcels_ParcelNumber",
                table: "Parcels",
                column: "ParcelNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Animals");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "FarmParcels");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Farms");

            migrationBuilder.DropTable(
                name: "Parcels");
        }
    }
}
