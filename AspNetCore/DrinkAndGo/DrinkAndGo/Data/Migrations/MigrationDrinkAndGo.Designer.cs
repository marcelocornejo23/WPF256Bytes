using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DrinkAndGo.Data.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("MigrationDrinkAndGo")]
    partial class MigrationDrinkAndGo
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "1.0.0-rc3")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRole", b =>
                {
                    b.Property<int>("CategoryId")
                        .UseSqlServerIdentityColumn();

                    b.Property<string>("CategoryName")
                        .HasAnnotation("MaxLength", 256);

                    b.Property<string>("Description")
                        .HasAnnotation("MaxLength", 256);

                    b.HasKey("CategoryId");

                    b.ToTable("Categories");
                });

            modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", b =>
                {
                    b.Property<int>("DrinkId")
                        .UseSqlServerIdentityColumn();

                    b.Property<int>("CategoryId");

                    b.Property<string>("ImageThumbnailUrl")
                        .HasAnnotation("MaxLength", 256);

                    b.Property<string>("ImageUrl")
                        .HasAnnotation("MaxLength", 256);

                    b.Property<bool>("InStock");

                    b.Property<bool>("IsPreferredDrink");

                    b.Property<string>("LongDescription")
                        .HasAnnotation("MaxLength", 256);

                    b.Property<string>("Name")
                        .HasAnnotation("MaxLength", 256);

                    b.Property<decimal>("Price");

                    b.Property<string>("ShortDescription")
                        .HasAnnotation("MaxLength", 256);

                    b.HasKey("DrinkId");

                    b.HasIndex("CategoryId");

                    b.ToTable("Drinks");
                });

          }
    }
}
