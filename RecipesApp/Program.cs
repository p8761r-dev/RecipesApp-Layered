using Microsoft.EntityFrameworkCore;

namespace RecipesApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                GetQuickRecipes(30);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Database update error: {ex.InnerException?.Message ?? ex.Message} ❌");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Invalid input format: {ex.Message} ⚠️");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message} 🚨");
            }
        }

        static void AddRecipe(string name, string instructions, int subCategoryId, int preparationTime = 30)
        {
            using var ctx = new RecipeContext();

            Recipe newRecipe = new()
            {
                Name = name,
                Instructions = instructions,
                PreparationTime = preparationTime,
                SubCategoryId = subCategoryId
            };

            ctx.Recipes.Add(newRecipe);
            ctx.SaveChanges();
            Console.WriteLine($"המתכון '{newRecipe.Name}' נוסף בהצלחה (מזהה: {newRecipe.Id})! ✅");
        }

        static void CreateRecipeFromUser()
        {
            using (var ctx = new RecipeContext())
            {
                Console.WriteLine("\n--- תתי קטגוריות קיימות ---");
                foreach (var sub in ctx.SubCategories)
                {
                    Console.WriteLine($"{sub.SubCategoryId} - {sub.Name}");
                }
            }

            Console.WriteLine("הכניסי את שם המתכון: ");
            string name = Console.ReadLine() ?? "";

            Console.WriteLine("הכניסי הוראות הכנה: ");
            string instructions = Console.ReadLine() ?? "";

            Console.WriteLine("הכניסי מספר (ID) של תת-קטגוריה: ");
            int subCategoryId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("הכניסי זמן הכנה בדקות (או לחצי Enter לברירת מחדל 30): ");
            string timeInput = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(timeInput))
            {
                AddRecipe(name: name, instructions: instructions, subCategoryId: subCategoryId);
            }

            else
            {
                int prepTime = int.Parse(timeInput);
                AddRecipe(name: name, instructions: instructions, subCategoryId: subCategoryId, preparationTime: prepTime);
            }
        }

        static void DeleteRecipeById(int recipeId)
        {
            using var ctx = new RecipeContext();

            Recipe? recipe = ctx.Recipes.Find(recipeId);

            if (recipe != null)
            {
                ctx.Recipes.Remove(recipe);
                ctx.SaveChanges();
                Console.WriteLine($"המתכון '{recipe.Name}' (מזהה {recipeId}) נמחק בהצלחה! 🗑️");
            }
            else
            {
                Console.WriteLine($"לא נמצא מתכון עם מזהה {recipeId}. ⚠️");
            }
        }

        static void DeleteRecipeByObject(Recipe recipeToDelete)
        {
            using var ctx = new RecipeContext();

            ctx.Recipes.Remove(recipeToDelete);
            ctx.SaveChanges();

            Console.WriteLine($"האובייקט '{recipeToDelete.Name}' נמחק בהצלחה! 🗑️");
        }

        static void GetQuickRecipes(int maxMinutes = 30)
        {
            using var ctx = new RecipeContext();

            var recipes = ctx.Recipes
                .Include(r => r.SubCategory)
                    .ThenInclude(s => s.Category)
                .Where(r => r.PreparationTime <= maxMinutes)
                .ToList();

            Console.WriteLine($"\n--- מתכונים עד {maxMinutes} דקות ---");
            foreach (var r in recipes)
            {
                Console.WriteLine($"מתכון: {r.Name} ({r.PreparationTime} דק') | תת-קטגוריה: {r.SubCategory.Name} | קטגוריה: {r.SubCategory.Category.Name}");
            }
        }
    }
}
