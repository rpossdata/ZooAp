using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ZooAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddFarmFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Animals",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Animals",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "Animals",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Bydło", 600.0, "Krowa mleczna", "Rasa holsztyńska", 12, "szt." });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Trzoda chlewna", 120.0, "Świnia hodowlana", null, 30, "szt." });

            migrationBuilder.InsertData(
                table: "Animals",
                columns: new[] { "Id", "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[,]
                {
                    { 3, "Drób", 2.5, "Kura niośka", "Produkcja jaj", 200, "szt." },
                    { 4, "Sprzęt", 4500.0, "Ciągnik", "John Deere 6130", 2, "szt." },
                    { 5, "Uprawy", 0.0, "Pszenica ozima", "Zbiory 2024", 5000, "kg" },
                    { 6, "Pasza", 0.0, "Pasza treściwa", "Dla bydła", 2000, "kg" },
                    { 7, "Środki ochrony", 0.0, "Herbicyd", "Do zwalczania chwastów", 50, "l" },
                    { 8, "Nawóz", 0.0, "Nawóz NPK", "Wiosenne nawożenie", 3000, "kg" }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$9Tv6CJbF6xRbWTXcfTWfNuXQu/OSQdOtP7UMwUEl7qZnj1aaanPuy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$mtHRXQ37OKlfD9Dmh0W6t./0iUH5I11A7rAUAB.mBjd.VPnIRueGG");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$YEEfWSrOm7Bdz2MNE89AoeQJG.wLjlgR4dqi.3ul8O4G/fVFY34R6");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Animals");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Animals");

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Mass", "Name" },
                values: new object[] { "Mammal", 190.5, "Lion" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Mass", "Name" },
                values: new object[] { "Bird", 4.5, "Eagle" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$RsyME3s/D4MYmsvk.1OAgONJXO4rQPvTGTnVCKPBGWLKecOoLua1O");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$hQmG8AmPCpeU4qzQTAvONu3L5wQB1r12w4rw6fKfji7UpgVkouQa.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$VhOqrwzeurq/Xhc1P.jsWuij1lEdZsw.j361fL963AB0PrILdGmeq");
        }
    }
}
