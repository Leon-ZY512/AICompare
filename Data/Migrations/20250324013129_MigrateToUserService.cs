using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class MigrateToUserService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_comparison_AspNetUsers_ApplicationUserId",
                table: "comparison");

            migrationBuilder.DropForeignKey(
                name: "FK_comparison_user_UserId",
                table: "comparison");

            migrationBuilder.DropForeignKey(
                name: "FK_question_AspNetUsers_ApplicationUserId",
                table: "question");

            migrationBuilder.DropForeignKey(
                name: "FK_question_user_UserId",
                table: "question");

            migrationBuilder.DropForeignKey(
                name: "FK_rating_AspNetUsers_ApplicationUserId",
                table: "rating");

            migrationBuilder.DropForeignKey(
                name: "FK_rating_user_UserId",
                table: "rating");

            migrationBuilder.DropForeignKey(
                name: "FK_subscription_user_UserId",
                table: "subscription");

            migrationBuilder.DropForeignKey(
                name: "FK_user_reward_AspNetUsers_ApplicationUserId",
                table: "user_reward");

            migrationBuilder.DropForeignKey(
                name: "FK_user_reward_user_UserId",
                table: "user_reward");

            migrationBuilder.DropForeignKey(
                name: "FK_user_subscription_AspNetUsers_ApplicationUserId",
                table: "user_subscription");

            migrationBuilder.DropForeignKey(
                name: "FK_user_subscription_user_UserId",
                table: "user_subscription");

            migrationBuilder.DropTable(
                name: "user");

            migrationBuilder.DropIndex(
                name: "IX_user_subscription_UserId",
                table: "user_subscription");

            migrationBuilder.DropIndex(
                name: "IX_subscription_UserId",
                table: "subscription");

            migrationBuilder.DropIndex(
                name: "IX_rating_UserId",
                table: "rating");

            migrationBuilder.DropIndex(
                name: "IX_question_UserId",
                table: "question");

            migrationBuilder.DropIndex(
                name: "IX_comparison_UserId",
                table: "comparison");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_reward",
                table: "user_reward");

            migrationBuilder.DropIndex(
                name: "IX_user_reward_UserId",
                table: "user_reward");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "user_subscription");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "subscription");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "rating");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "question");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "comparison");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "user_reward");

            migrationBuilder.RenameTable(
                name: "user_reward",
                newName: "UserReward");

            migrationBuilder.RenameIndex(
                name: "IX_user_reward_ApplicationUserId",
                table: "UserReward",
                newName: "IX_UserReward_ApplicationUserId");

            migrationBuilder.UpdateData(
                table: "user_subscription",
                keyColumn: "ApplicationUserId",
                keyValue: null,
                column: "ApplicationUserId",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "user_subscription",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "rating",
                keyColumn: "ApplicationUserId",
                keyValue: null,
                column: "ApplicationUserId",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "rating",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "question",
                keyColumn: "ApplicationUserId",
                keyValue: null,
                column: "ApplicationUserId",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "question",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "comparison",
                keyColumn: "ApplicationUserId",
                keyValue: null,
                column: "ApplicationUserId",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "comparison",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "UserReward",
                keyColumn: "ApplicationUserId",
                keyValue: null,
                column: "ApplicationUserId",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "UserReward",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserReward",
                table: "UserReward",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_comparison_AspNetUsers_ApplicationUserId",
                table: "comparison",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_question_AspNetUsers_ApplicationUserId",
                table: "question",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_rating_AspNetUsers_ApplicationUserId",
                table: "rating",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_subscription_AspNetUsers_ApplicationUserId",
                table: "user_subscription",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserReward_AspNetUsers_ApplicationUserId",
                table: "UserReward",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_comparison_AspNetUsers_ApplicationUserId",
                table: "comparison");

            migrationBuilder.DropForeignKey(
                name: "FK_question_AspNetUsers_ApplicationUserId",
                table: "question");

            migrationBuilder.DropForeignKey(
                name: "FK_rating_AspNetUsers_ApplicationUserId",
                table: "rating");

            migrationBuilder.DropForeignKey(
                name: "FK_user_subscription_AspNetUsers_ApplicationUserId",
                table: "user_subscription");

            migrationBuilder.DropForeignKey(
                name: "FK_UserReward_AspNetUsers_ApplicationUserId",
                table: "UserReward");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserReward",
                table: "UserReward");

            migrationBuilder.RenameTable(
                name: "UserReward",
                newName: "user_reward");

            migrationBuilder.RenameIndex(
                name: "IX_UserReward_ApplicationUserId",
                table: "user_reward",
                newName: "IX_user_reward_ApplicationUserId");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "user_subscription",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "user_subscription",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "subscription",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "rating",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "rating",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "question",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "question",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "comparison",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "comparison",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "user_reward",
                type: "varchar(255)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "user_reward",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_reward",
                table: "user_reward",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Email = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastLoginAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Password = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_user_subscription_UserId",
                table: "user_subscription",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_subscription_UserId",
                table: "subscription",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_rating_UserId",
                table: "rating",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_question_UserId",
                table: "question",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_comparison_UserId",
                table: "comparison",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_reward_UserId",
                table: "user_reward",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_comparison_AspNetUsers_ApplicationUserId",
                table: "comparison",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_comparison_user_UserId",
                table: "comparison",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_question_AspNetUsers_ApplicationUserId",
                table: "question",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_question_user_UserId",
                table: "question",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_rating_AspNetUsers_ApplicationUserId",
                table: "rating",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_rating_user_UserId",
                table: "rating",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_subscription_user_UserId",
                table: "subscription",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_user_reward_AspNetUsers_ApplicationUserId",
                table: "user_reward",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_user_reward_user_UserId",
                table: "user_reward",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_subscription_AspNetUsers_ApplicationUserId",
                table: "user_subscription",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_user_subscription_user_UserId",
                table: "user_subscription",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id");
        }
    }
}
