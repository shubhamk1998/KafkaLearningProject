using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KafkaLearning.EmailService.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultEmailTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EmailTemplates",
                columns: new[] { "Id", "BodyTemplate", "CreatedAt", "EventTypeId", "IsActive", "SubjectTemplate", "UpdatedAt" },
                values: new object[] { 1, "Hello {{CustomerName}},\r\n\r\nYour order {{OrderId}} has been created successfully.\r\n\r\nOrder Amount: {{Amount}}\r\n\r\nThank you for shopping with us.", new DateTimeOffset(new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, true, "Order Confirmation - {{OrderId}}", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EmailTemplates",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
