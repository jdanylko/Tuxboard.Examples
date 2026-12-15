using System;
using AsyncWidgets.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AsyncWidgets.Data.Migrations.TuxboardContext
{
    /// <summary>
    /// Data-only migration: registers the "visitorschart" widget (a Chart.js line chart),
    /// its title setting, and places it on both default dashboards.
    /// Existing users can add it from the Add Widget dialog.
    /// </summary>
    [DbContext(typeof(TuxboardRoleDbContext))]
    [Migration("20261215120000_AddVisitorsChartWidget")]
    public partial class AddVisitorsChartWidget : Migration
    {
        private static readonly Guid WidgetId = new("634c1566-b763-4b31-8fbd-d881a81ae9fd");
        private static readonly Guid WidgetDefaultId = new("3e0de2be-3376-4f3c-9684-184cccb17db3");
        private static readonly Guid DefaultWidgetId = new("90f564f8-e085-404c-b1f4-5eff71e9fa5f");
        private static readonly Guid NewUserDefaultWidgetId = new("a21fd2c2-cdfe-43a0-b925-26c089b7f44a");

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Widget",
                columns: new[] { "WidgetId", "CanDelete", "Description", "GroupName", "ImageUrl", "Moveable", "Name", "Permission", "Title", "UseSettings", "UseTemplate" },
                columnTypes: new[] { "uniqueidentifier", "bit", "text", "varchar(15)", "varchar(200)", "bit", "varchar(50)", "int", "varchar(30)", "bit", "bit" },
                values: new object[] { WidgetId, true, "Line chart of visitors per month (Chart.js)", "Example", "", true, "visitorschart", 0, "Monthly Visitors", true, true });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "WidgetDefault",
                columns: new[] { "WidgetDefaultId", "DefaultValue", "SettingIndex", "SettingName", "SettingTitle", "SettingType", "WidgetId" },
                columnTypes: new[] { "uniqueidentifier", "varchar(max)", "int", "varchar(20)", "varchar(100)", "smallint", "uniqueidentifier" },
                values: new object[] { WidgetDefaultId, "Monthly Visitors", 1, "widgettitle", "Title", (short)0, WidgetId });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "DashboardDefaultWidget",
                columns: new[] { "DefaultWidgetId", "ColumnIndex", "DashboardDefaultId", "LayoutRowId", "WidgetId", "WidgetIndex" },
                columnTypes: new[] { "uniqueidentifier", "int", "uniqueidentifier", "uniqueidentifier", "uniqueidentifier", "int" },
                values: new object[,]
                {
                    { DefaultWidgetId, 1, new Guid("1623f469-d9f0-400c-8a4c-b4366233f485"), new Guid("62487409-221b-40ff-a62b-fc3046b97ccb"), WidgetId, 3 },
                    { NewUserDefaultWidgetId, 0, new Guid("0d96a18e-90b8-4a9f-9df1-126653d68fe6"), new Guid("d58afcd2-2007-4fd0-87a9-93c85c667f3f"), WidgetId, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "DashboardDefaultWidget",
                keyColumn: "DefaultWidgetId",
                keyColumnType: "uniqueidentifier",
                keyValue: DefaultWidgetId);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "DashboardDefaultWidget",
                keyColumn: "DefaultWidgetId",
                keyColumnType: "uniqueidentifier",
                keyValue: NewUserDefaultWidgetId);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "WidgetDefault",
                keyColumn: "WidgetDefaultId",
                keyColumnType: "uniqueidentifier",
                keyValue: WidgetDefaultId);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Widget",
                keyColumn: "WidgetId",
                keyColumnType: "uniqueidentifier",
                keyValue: WidgetId);
        }
    }
}
