using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZooAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAvatars : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AvatarData",
                table: "Users",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PendingAvatarData",
                table: "Users",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AvatarData", "PasswordHash", "PendingAvatarData" },
                values: new object[] { null, "$2a$11$po9WIyCgch4x3aZ178rFZeZOkwgirbdcpAT8T5gdJrIMT6PBBQocK", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AvatarData", "PasswordHash", "PendingAvatarData" },
                values: new object[] { null, "$2a$11$b07VfgMe56ULn50VYOFNNu4GP3MvuLTTxQQ/zAdtCpMyPuMh3kWAm", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AvatarData", "PasswordHash", "PendingAvatarData" },
                values: new object[] { null, "$2a$11$DDb/6ve6NVUqXCuynPnNvOX4XU8qilitlHBg3URxS1Brmb.FuWhtm", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvatarData",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PendingAvatarData",
                table: "Users");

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
    }
}
