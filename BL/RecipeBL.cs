using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DAL.Models;

namespace BL
{
    public class RecipeBL
    {
        private readonly RecipeDAL _recipeDal = new RecipeDAL();

        public List<Recipe> GetAll()
        {
            return _recipeDal.GetAll();
        }

        public void AddNew(Recipe newRecipe)
        {
            _recipeDal.AddNew(newRecipe);
        }
    }
}
