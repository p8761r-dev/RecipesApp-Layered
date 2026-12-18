using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace DAL
{
    public class RecipeContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Recipe> Recipes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=RecipesDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SubCategory>()
                .HasOne(s => s.Category)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "בשרי" },
                new Category { CategoryId = 2, Name = "חלבי" },
                new Category { CategoryId = 3, Name = "פרווה" }
                );

            modelBuilder.Entity<SubCategory>().HasData(
                new SubCategory { SubCategoryId = 1, Name = "תבשילים", Description = "מנות עיקריות חמות", CategoryId = 1 },
                new SubCategory { SubCategoryId = 2, Name = "גלידות", Description = "קינוחים קפואים", CategoryId = 2 },
                new SubCategory { SubCategoryId = 3, Name = "סלטים", Description = "מנות ראשונות ותוספות", CategoryId = 3 }
                );

            modelBuilder.Entity<Recipe>().HasData(
                new Recipe { Id = 1, Name = "צלי בקר", Instructions = "צורבים את הבשר בסיר, מוסיפים ירקות שורש ונוזלים ומבשלים שעתיים על אש נמוכה", PreparationTime = 120, SubCategoryId = 1 },
                new Recipe { Id = 2, Name = "גלידת חמאת בוטנים", Instructions = "מקציפים שמנת מתוקה, מקפלים פנימה חמאת בוטנים ומקפיאים ללילה", PreparationTime = 15, SubCategoryId = 2 },
                new Recipe { Id = 3, Name = "סלט קינואה ועשבי תיבול", Instructions = "מבשלים קינואה, מצננים ומערבבים עם פטרוזליה, נענע, חמוציות ושמן זית", PreparationTime = 20, SubCategoryId = 3 }
                );
        }
    }
}
