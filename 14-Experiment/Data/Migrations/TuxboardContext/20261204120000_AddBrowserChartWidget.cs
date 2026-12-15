using System;
using AsyncWidgets.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AsyncWidgets.Data.Migrations.TuxboardContext
{
    /// <summary>
    /// Data-only migration: registers the "browserchart" widget, its title setting,
    /// and places it on both default dashboards (the new-user Hello World one and the one with the sample table).
    /// </summary>
    [DbContext(typeof(TuxboardRoleDbContext))]
    [Migration("20261204120000_AddBrowserChartWidget")]
    public partial class AddBrowserChartWidget : Migration
    {
        private static readonly Guid WidgetId = new("94c91734-d80a-4e7a-bc90-296002e0ce1e");
        private static readonly Guid WidgetDefaultId = new("e2cbe8e1-cea3-4f8d-aabc-75f90c80fc1a");
        private static readonly Guid DefaultWidgetId = new("a00b31d5-9e8b-4bbd-bc3d-3cda4c967609");
        private static readonly Guid NewUserDefaultWidgetId = new("8cc2b7f7-a8c9-4c48-9c43-eae717d99c31");

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Widget",
                columns: new[] { "WidgetId", "CanDelete", "Description", "GroupName", "ImageUrl", "Moveable", "Name", "Permission", "Title", "UseSettings", "UseTemplate" },
                columnTypes: new[] { "uniqueidentifier", "bit", "text", "varchar(15)", "varchar(200)", "bit", "varchar(50)", "int", "varchar(30)", "bit", "bit" },
                values: new object[] { WidgetId, true, "Pie chart of browser usage", "Example", "", true, "browserchart", 0, "Browser Share", true, true });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "WidgetDefault",
                columns: new[] { "WidgetDefaultId", "DefaultValue", "SettingIndex", "SettingName", "SettingTitle", "SettingType", "WidgetId" },
                columnTypes: new[] { "uniqueidentifier", "varchar(max)", "int", "varchar(20)", "varchar(100)", "smallint", "uniqueidentifier" },
                values: new object[] { WidgetDefaultId, "Browser Share", 1, "widgettitle", "Title", (short)0, WidgetId });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "DashboardDefaultWidget",
                columns: new[] { "DefaultWidgetId", "ColumnIndex", "DashboardDefaultId", "LayoutRowId", "WidgetId", "WidgetIndex" },
                columnTypes: new[] { "uniqueidentifier", "int", "uniqueidentifier", "uniqueidentifier", "uniqueidentifier", "int" },
                values: new object[,]
                {
                    { DefaultWidgetId, 1, new Guid("1623f469-d9f0-400c-8a4c-b4366233f485"), new Guid("62487409-221b-40ff-a62b-fc3046b97ccb"), WidgetId, 2 },
                    { NewUserDefaultWidgetId, 0, new Guid("0d96a18e-90b8-4a9f-9df1-126653d68fe6"), new Guid("d58afcd2-2007-4fd0-87a9-93c85c667f3f"), WidgetId, 1 }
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
