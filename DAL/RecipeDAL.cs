using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class RecipeDAL
    {
        public List<Recipe> GetAll()
        {
            using (var context = new RecipeContext())
            {
                return context.Recipes
                    .Include(r => r.SubCategory)
                    .ToList();
            }
        }

        public void AddNew(Recipe newRecipe)
        {
            using (var context = new RecipeContext())
            {
                context.Recipes.Add(newRecipe);
                context.SaveChanges();
            }
        }
    }
}
