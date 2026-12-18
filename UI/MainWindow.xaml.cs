using System.Security.Claims;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BL;

namespace UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly RecipeBL _recipeBl = new RecipeBL();

        public MainWindow()
        {
            InitializeComponent();
            LoadRecipes();
        }

        private void LoadRecipes()
        {
            // משיכת כל המתכונים דרך ה-BL והצמדתם ל-DataGrid
            RecipesGrid.ItemsSource = _recipeBl.GetAll();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadRecipes();
        }

        private void AddRecipeButton_Click(object sender, RoutedEventArgs e)
        {
            // פתיחת חלון ההוספה כמודאלי (מחכה שיסגר) ואז רענון הטבלה
            var addWindow = new AddRecipeWindow
            {
                Owner = this
            };

            bool? result = addWindow.ShowDialog();
            if (result == true)
            {
                LoadRecipes();
            }
        }
    }
}