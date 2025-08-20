using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTreckerRestApi.Migrations
{
    /// <inheritdoc />
    public partial class FixTableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_project_ProjectID",
                table: "task");

            migrationBuilder.DropForeignKey(
                name: "FK_task_status_StatusID",
                table: "task");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_status",
                table: "status");

            migrationBuilder.DropPrimaryKey(
                name: "PK_task",
                table: "task");

            migrationBuilder.DropPrimaryKey(
                name: "PK_project",
                table: "project");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "status",
                newName: "Status");

            migrationBuilder.RenameTable(
                name: "task",
                newName: "Tasks");

            migrationBuilder.RenameTable(
                name: "project",
                newName: "Projects");

            migrationBuilder.RenameIndex(
                name: "IX_users_TelegramID",
                table: "Users",
                newName: "IX_Users_TelegramID");

            migrationBuilder.RenameIndex(
                name: "IX_task_StatusID",
                table: "Tasks",
                newName: "IX_Tasks_StatusID");

            migrationBuilder.RenameIndex(
                name: "IX_task_ProjectID",
                table: "Tasks",
                newName: "IX_Tasks_ProjectID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "IDuser");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Status",
                table: "Status",
                column: "IDstatus");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks",
                column: "IDtask");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Projects",
                table: "Projects",
                column: "IDproject");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Projects_ProjectID",
                table: "Tasks",
                column: "ProjectID",
                principalTable: "Projects",
                principalColumn: "IDproject",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Status_StatusID",
                table: "Tasks",
                column: "StatusID",
                principalTable: "Status",
                principalColumn: "IDstatus",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Projects_ProjectID",
                table: "Tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Status_StatusID",
                table: "Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Status",
                table: "Status");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Projects",
                table: "Projects");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "Status",
                newName: "status");

            migrationBuilder.RenameTable(
                name: "Tasks",
                newName: "task");

            migrationBuilder.RenameTable(
                name: "Projects",
                newName: "project");

            migrationBuilder.RenameIndex(
                name: "IX_Users_TelegramID",
                table: "users",
                newName: "IX_users_TelegramID");

            migrationBuilder.RenameIndex(
                name: "IX_Tasks_StatusID",
                table: "task",
                newName: "IX_task_StatusID");

            migrationBuilder.RenameIndex(
                name: "IX_Tasks_ProjectID",
                table: "task",
                newName: "IX_task_ProjectID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "IDuser");

            migrationBuilder.AddPrimaryKey(
                name: "PK_status",
                table: "status",
                column: "IDstatus");

            migrationBuilder.AddPrimaryKey(
                name: "PK_task",
                table: "task",
                column: "IDtask");

            migrationBuilder.AddPrimaryKey(
                name: "PK_project",
                table: "project",
                column: "IDproject");

            migrationBuilder.AddForeignKey(
                name: "FK_task_project_ProjectID",
                table: "task",
                column: "ProjectID",
                principalTable: "project",
                principalColumn: "IDproject",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_task_status_StatusID",
                table: "task",
                column: "StatusID",
                principalTable: "status",
                principalColumn: "IDstatus",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
