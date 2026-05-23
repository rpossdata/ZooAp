using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZooAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanAdd",
                table: "Users",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanDelete",
                table: "Users",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanEdit",
                table: "Users",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CanAdd", "CanDelete", "CanEdit", "PasswordHash" },
                values: new object[] { false, false, false, "$2a$11$sGz5ntPrM4iIAprdC0uDheGxqH2.7yidbgqtAKpfwMhzMuQNtahHK" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CanAdd", "CanDelete", "CanEdit", "PasswordHash" },
                values: new object[] { false, false, false, "$2a$11$g8vTesb3vayHECWoE4jzz.725C3fg0giiiLthoHK5y4Zzcw0BVBpu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CanAdd", "CanDelete", "CanEdit", "PasswordHash" },
                values: new object[] { false, false, false, "$2a$11$hoV/gUubCpvjjRUo4hmpnebBM.NytGqM5FTXyGtAooPqRgasLKRz6" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanAdd",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanDelete",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanEdit",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$pu0jLygpEbPgGiB3LbnzSuwylLrJ1VOcLH7ZhcMz2qOHz3KWfl.li");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$6N.67Leoyptg9Yl/7qPaXO.tmVHvUfpqs1xmT2sTKgGiANJ7RM19W");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$06FZwVP5JNEU2TasUglg8Op3XFav9w6MhD6cI8h8g40rQuuNK7NwW");
        }
    }
}
