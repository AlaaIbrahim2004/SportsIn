using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsInDAL.Migrations
{
    public partial class SyncSnapshotAfterMerge : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // سايبينها فاضية قصداً عشان الداتابيز سليمة أصلاً 
            // إحنا بس بنعمل المايجريشن دي عشان نحدث ملف الـ Snapshot
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // سايبينها فاضية برضه
        }
    }
}