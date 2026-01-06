using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // AI Models
            migrationBuilder.InsertData(
                table: "ai_model",
                columns: new[] { "Id", "Name", "Provider", "Description", "ApiEndpoint", "IsActive" },
                values: new object[,]
                {
                    { 1, "GPT-4", "OpenAI", "Advanced language model from OpenAI", "https://api.openai.com/v1/chat/completions", true },
                    { 2, "Claude 3.5 Sonnet", "Anthropic", "Anthropic's advanced language model", "https://api.anthropic.com/v1/messages", true },
                    { 3, "DeepSeek V3", "DeepSeek", "DeepSeek's language model", "https://api.deepseek.com/v1/chat", true },
                    { 4, "Gemini Pro", "Google", "Google's advanced language model", "https://api.google.com/v1/models/gemini-pro", true }
                });

            // Categories
            migrationBuilder.InsertData(
                table: "category",
                columns: new[] { "Id", "Name", "Description", "IsActive" },
                values: new object[,]
                {
                    { 4, "Programming", "Programming and software development questions", true },
                    { 5, "Mathematics", "Mathematics and statistics questions", true },
                    { 6, "Science", "Science and technology questions", true },
                    { 7, "History", "History and culture questions", true },
                    { 8, "Literature", "Literature and arts questions", true },
                    { 9, "Other", "Other types of questions", true }
                });

            // Subscription
            migrationBuilder.InsertData(
                table: "subscription",
                columns: new[] { "Id", "Name", "Price", "Duration", "Features", "IsActive" },
                values: new object[]
                { 1, "Premium", 19.99, 30, "Combine AI responses, Priority processing, Advanced analytics", true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Delete the seed data
            migrationBuilder.DeleteData(table: "ai_model", keyColumn: "Id", keyValue: 1);
            migrationBuilder.DeleteData(table: "ai_model", keyColumn: "Id", keyValue: 2);
            migrationBuilder.DeleteData(table: "ai_model", keyColumn: "Id", keyValue: 3);
            migrationBuilder.DeleteData(table: "ai_model", keyColumn: "Id", keyValue: 4);
            
            migrationBuilder.DeleteData(table: "category", keyColumn: "Id", keyValue: 4);
            migrationBuilder.DeleteData(table: "category", keyColumn: "Id", keyValue: 5);
            migrationBuilder.DeleteData(table: "category", keyColumn: "Id", keyValue: 6);
            migrationBuilder.DeleteData(table: "category", keyColumn: "Id", keyValue: 7);
            migrationBuilder.DeleteData(table: "category", keyColumn: "Id", keyValue: 8);
            migrationBuilder.DeleteData(table: "category", keyColumn: "Id", keyValue: 9);
            
            migrationBuilder.DeleteData(table: "subscription", keyColumn: "Id", keyValue: 1);
        }
    }
}
