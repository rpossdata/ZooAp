using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ZooAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Mass", "Notes", "Quantity" },
                values: new object[] { 620.0, "Rasa holsztyńska, średnia produkcja 28 l/dzień", 14 });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity" },
                values: new object[] { "Bydło", 900.0, "Byk rozpłodowy", "Limousin, 3 lata", 1 });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity" },
                values: new object[] { "Bydło", 85.0, "Cielę", "Urodziny wiosna 2025", 6 });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity" },
                values: new object[] { "Trzoda chlewna", 230.0, "Locha hodowlana", "Rasa wielka biała", 8 });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Trzoda chlewna", 310.0, "Knur", "Pietrain", 1, "szt." });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Trzoda chlewna", 12.0, "Prosię", "Odchów wiosenny", 42, "szt." });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Drób", 2.5, "Kura niośka", "Rasa Isa Brown, produkcja jaj", 350, "szt." });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Drób", 3.2000000000000002, "Kogut", "Stado reprodukcyjne", 5, "szt." });

            migrationBuilder.InsertData(
                table: "Animals",
                columns: new[] { "Id", "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[,]
                {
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

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$HdL.LUN61kZHVh6FH39qXePMPNcfiH3GE/GJgc4XrK6jTHoAXMXf6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$.RDHzJ8vKnb7Z8KbUkENJuIYFrKL5B25LBkpgBfITbcNDf5S/Ye/6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$j4b6/MA9tzcZH5MDIVR44uTXcMR8VpEm5fdKLUjJARu92nGffW8C.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Mass", "Notes", "Quantity" },
                values: new object[] { 600.0, "Rasa holsztyńska", 12 });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity" },
                values: new object[] { "Trzoda chlewna", 120.0, "Świnia hodowlana", null, 30 });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity" },
                values: new object[] { "Drób", 2.5, "Kura niośka", "Produkcja jaj", 200 });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity" },
                values: new object[] { "Sprzęt", 4500.0, "Ciągnik", "John Deere 6130", 2 });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Uprawy", 0.0, "Pszenica ozima", "Zbiory 2024", 5000, "kg" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Pasza", 0.0, "Pasza treściwa", "Dla bydła", 2000, "kg" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Środki ochrony", 0.0, "Herbicyd", "Do zwalczania chwastów", 50, "l" });

            migrationBuilder.UpdateData(
                table: "Animals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Category", "Mass", "Name", "Notes", "Quantity", "Unit" },
                values: new object[] { "Nawóz", 0.0, "Nawóz NPK", "Wiosenne nawożenie", 3000, "kg" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$sGz5ntPrM4iIAprdC0uDheGxqH2.7yidbgqtAKpfwMhzMuQNtahHK");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$g8vTesb3vayHECWoE4jzz.725C3fg0giiiLthoHK5y4Zzcw0BVBpu");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$hoV/gUubCpvjjRUo4hmpnebBM.NytGqM5FTXyGtAooPqRgasLKRz6");
        }
    }
}
