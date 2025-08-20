using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskTreckerRestApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "project",
                columns: table => new
                {
                    IDproject = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NameProject = table.Column<string>(type: "text", nullable: false),
                    DescriptionProject = table.Column<string>(type: "text", nullable: true),
                    DateCreateProject = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateUpdateProject = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project", x => x.IDproject);
                });

            migrationBuilder.CreateTable(
                name: "status",
                columns: table => new
                {
                    IDstatus = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    namestatuc = table.Column<string>(type: "text", nullable: false),
                    colorCode = table.Column<string>(type: "text", nullable: true),
                    isSystem = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_status", x => x.IDstatus);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    IDuser = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TelegramID = table.Column<long>(type: "bigint", nullable: false),
                    ShortName = table.Column<string>(type: "text", nullable: false),
                    FirstName = table.Column<string>(type: "text", nullable: true),
                    LastName = table.Column<string>(type: "text", nullable: true),
                    PhotoURL = table.Column<string>(type: "text", nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.IDuser);
                });

            migrationBuilder.CreateTable(
                name: "task",
                columns: table => new
                {
                    IDtask = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StatusID = table.Column<int>(type: "integer", nullable: false),
                    ProjectID = table.Column<int>(type: "integer", nullable: false),
                    NameTask = table.Column<string>(type: "text", nullable: false),
                    DescriptionTask = table.Column<string>(type: "text", nullable: true),
                    DateBeginTask = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateEndTask = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateCreateTask = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateUpdateTask = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_task", x => x.IDtask);
                    table.ForeignKey(
                        name: "FK_task_project_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "project",
                        principalColumn: "IDproject",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_task_status_StatusID",
                        column: x => x.StatusID,
                        principalTable: "status",
                        principalColumn: "IDstatus",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "status",
                columns: new[] { "IDstatus", "colorCode", "isSystem", "namestatuc" },
                values: new object[,]
                {
                    { 1, "#3498db", true, "Новая" },
                    { 2, "#f1c40f", true, "В работе" },
                    { 3, "#2ecc71", true, "Завершена" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_task_ProjectID",
                table: "task",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_task_StatusID",
                table: "task",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_users_TelegramID",
                table: "users",
                column: "TelegramID",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "task");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "project");

            migrationBuilder.DropTable(
                name: "status");
        }
    }
}
