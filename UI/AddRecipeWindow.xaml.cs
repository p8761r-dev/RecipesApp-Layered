using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BL;
using DAL.Models;

namespace UI
{
    /// <summary>
    /// Interaction logic for AddRecipeWindow.xaml
    /// </summary>
    public partial class AddRecipeWindow : Window
    {
        private readonly RecipeBL _recipeBl = new RecipeBL();

        public AddRecipeWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // בדיקה בסיסית ששם המתכון הוזן
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("חובה להזין שם מתכון.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // המרת המספרים בבטחה
            if (!int.TryParse(PrepTimeTextBox.Text, out int prepTime))
            {
                MessageBox.Show("זמן הכנה חייב להיות מספר שלם.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(SubCategoryIdTextBox.Text, out int subCategoryId))
            {
                MessageBox.Show("מזהה תת-קטגוריה חייב להיות מספר שלם קיים במסד הנתונים.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // יצירת האובייקט ושליחתו דרך שכבת ה-BL
            Recipe newRecipe = new Recipe
            {
                Name = NameTextBox.Text,
                PreparationTime = prepTime,
                SubCategoryId = subCategoryId,
                Instructions = InstructionsTextBox.Text,
                Notes = NotesTextBox.Text
            };

            try
            {
                _recipeBl.AddNew(newRecipe);
                DialogResult = true; // מאותת ל-MainWindow לרענן את הטבלה
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בשמירה: {ex.Message}", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}