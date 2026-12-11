using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EirLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AppendOnlyLedgerTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ledger tables can't be converted in place, so drop (if present) and recreate
            migrationBuilder.Sql("IF OBJECT_ID(N'[dbo].[TicketEvents]', N'U') IS NOT NULL DROP TABLE [dbo].[TicketEvents];");
            migrationBuilder.Sql("IF OBJECT_ID(N'[dbo].[MaintenanceTickets]', N'U') IS NOT NULL DROP TABLE [dbo].[MaintenanceTickets];");

            migrationBuilder.Sql(@"
                CREATE TABLE [dbo].[MaintenanceTickets] (
                    [TicketId] int NOT NULL IDENTITY(1,1),
                    [TenancyId] int NOT NULL,
                    [RaisedByUserId] int NOT NULL,
                    [Title] nvarchar(120) NOT NULL,
                    [Description] nvarchar(2000) NOT NULL,
                    [CreatedUtc] datetime2 NOT NULL DEFAULT (getutcdate()),
                    CONSTRAINT [PK_MaintenanceTickets] PRIMARY KEY ([TicketId])
                )
                WITH (LEDGER = ON (APPEND_ONLY = ON));
            ");

            migrationBuilder.Sql(@"
                CREATE TABLE [dbo].[TicketEvents] (
                    [TicketEventId] int NOT NULL IDENTITY(1,1),
                    [TicketId] int NOT NULL,
                    [Status] nvarchar(20) NOT NULL,
                    [ChangedByUserId] int NOT NULL,
                    [ChangedUtc] datetime2 NOT NULL DEFAULT (getutcdate()),
                    CONSTRAINT [PK_TicketEvents] PRIMARY KEY ([TicketEventId]),
                    CONSTRAINT [FK_TicketEvents_MaintenanceTickets_TicketId] FOREIGN KEY ([TicketId])
                        REFERENCES [dbo].[MaintenanceTickets] ([TicketId])
                        ON DELETE NO ACTION
                )
                WITH (LEDGER = ON (APPEND_ONLY = ON));
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX [IX_TicketEvents_TicketId]
                    ON [dbo].[TicketEvents] ([TicketId]);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE [dbo].[TicketEvents];");
            migrationBuilder.Sql("DROP TABLE [dbo].[MaintenanceTickets];");

            migrationBuilder.CreateTable(
                name: "MaintenanceTickets",
                columns: table => new
                {
                    TicketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenancyId = table.Column<int>(type: "int", nullable: false),
                    RaisedByUserId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceTickets", x => x.TicketId);
                });

            migrationBuilder.CreateTable(
                name: "TicketEvents",
                columns: table => new
                {
                    TicketEventId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: false),
                    ChangedUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketEvents", x => x.TicketEventId);
                    table.ForeignKey(
                        name: "FK_TicketEvents_MaintenanceTickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "MaintenanceTickets",
                        principalColumn: "TicketId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TicketEvents_TicketId",
                table: "TicketEvents",
                column: "TicketId");
        }
    }
}