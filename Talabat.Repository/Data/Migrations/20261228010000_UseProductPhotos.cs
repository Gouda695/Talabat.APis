using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Talabat.Repository.Data.Migrations
{
    // Data only: points products and past orders at the photos that replaced the drawings.
    public partial class UseProductPhotos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Products SET PictureUrl = REPLACE(PictureUrl, '.svg', '.jpg') WHERE PictureUrl LIKE 'images/products/%.svg'");
            migrationBuilder.Sql("UPDATE OrderItems SET Product_PictureUrl = REPLACE(Product_PictureUrl, '.svg', '.jpg') WHERE Product_PictureUrl LIKE 'images/products/%.svg'");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE OrderItems SET Product_PictureUrl = REPLACE(Product_PictureUrl, '.jpg', '.svg') WHERE Product_PictureUrl LIKE 'images/products/%.jpg'");
            migrationBuilder.Sql("UPDATE Products SET PictureUrl = REPLACE(PictureUrl, '.jpg', '.svg') WHERE PictureUrl LIKE 'images/products/%.jpg'");
        }
    }
}
