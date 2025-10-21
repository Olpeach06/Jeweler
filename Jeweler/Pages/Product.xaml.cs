using Jeweler.AppData;
using System;
using System.Collections;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Jeweler.Pages
{
    /// <summary>
    /// Логика взаимодействия для Product.xaml
    /// </summary>
    public partial class Product : Page
    {
        private object filteredProducts;

        public Product()
        {
            InitializeComponent();
            LoadFilters();
            //RefreshProducts();

        }

        private void LoadFilters()
        {
            try
            {
                var categories = AppConnect.modeldb.Category.ToList();
                var allCategories = new List<Category> { new Category { Name = "Все категории" } };
                allCategories.AddRange(categories);
                ComboFilter.ItemsSource = allCategories;
                ComboFilter.SelectedIndex = 0;
                var sortList = new List<string>
            {
                "По умолчанию",
                "По цене (убыв.)",
                "По цене (возр.)",
                "По названию (А-Я)",
                "По названию (Я-А)",
                "По количеству (убыв.)",
                "По количеству (возр.)"
            };
                ComboSort.ItemsSource = sortList;
                ComboSort.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}");
            }
        }

        //private void RefreshProducts()
        //{
        //    try
        //    {
        //        var products = FindProducts(filteredProducts);
        //        listProduct.ItemsSource = products;

        //        if (products.())
        //        {
        //            tbCounter.Text = $"Найдено {GetCount(products)} товаров";
        //        }
        //        else
        //        {
        //            tbCounter.Text = "Товары не найдены";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}");
        //        tbCounter.Text = "Ошибка загрузки";
        //    }
        //}

        private object GetCount(IEnumerable products)
        {
            throw new NotImplementedException();
        }

        private IEnumerable FindProducts(object filteredProducts)
        {
            throw new NotImplementedException();
        }

        //private List<Product> FindProducts(IEnumerable<Jeweler.Product> filteredProducts)
        //{
        //    try
        //    {
        //        var allProducts = AppConnect.modeldb.Product.ToList();
        //        var filteredProducts = allProducts.AsEnumerable();

        //        if (!string.IsNullOrEmpty(TextSearch.Text) && TextSearch.Text != "Поиск...")
        //        {
        //            string searchText = TextSearch.Text.ToLower();
        //            filteredProducts = filteredProducts.Where(p =>
        //                (p.IDName != null && p.NameProduct.Name.ToLower().Contains(searchText)) ||
        //                (p.Description != null && p.Description.ToLower().Contains(searchText)) ||
        //                (p.IDManufacturer != null && p.Manufacturer.Name.ToLower().Contains(searchText)) ||
        //                (p.Article != null && p.Article.ToLower().Contains(searchText)));
        //        }

        //        if (ComboFilter.SelectedIndex > 0 && ComboFilter.SelectedItem is Category selectedCategory)
        //        {
        //            filteredProducts = filteredProducts.Where(p =>
        //                p.Category != null && p.Category.ID == selectedCategory.ID);
        //        }

        //        switch (ComboSort.SelectedIndex)
        //        {
        //            case 1:
        //                filteredProducts = filteredProducts.OrderByDescending(p => p.Cost);
        //                break;
        //            case 2:
        //                filteredProducts = filteredProducts.OrderBy(p => p.Cost);
        //                break;
        //            default:
        //                filteredProducts = filteredProducts.OrderBy(p => p.ID);
        //                break;
        //        }

        //        return filteredProducts.ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка поиска товаров: {ex.Message}");
        //        return new List<Product>();
        //    }
        //}

        //private void ComboFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    RefreshProducts();
        //}

        //private void TextSearch_TextChanged(object sender, TextChangedEventArgs e)
        //{
        //    RefreshProducts();
        //}

        //private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    RefreshProducts();
        //}

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.frameMain.Navigate(new AddEditProduct());
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = listProduct.SelectedItem as Product;

            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для редактирования!",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AppFrame.frameMain.Navigate(new AddEditProduct());
        }

        //private void btnDelete_Click(object sender, RoutedEventArgs e)
        //{
        //    var selectedProduct = listProduct.SelectedItem as Product;

        //    if (selectedProduct == null)
        //    {
        //        MessageBox.Show("Выберите товар для удаления!",
        //            "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        //        return;
        //    }

        //    if (MessageBox.Show($"Вы точно хотите удалить товар '{selectedProduct.ID?.Name}'?",
        //        "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //    {
        //        try
        //        {
        //            var productToDelete = AppConnect.modeldb.Product.FirstOrDefault(p => p.ID == selectedProduct.ID);
        //            if (productToDelete != null)
        //            {
        //                AppConnect.modeldb.Product.Remove(productToDelete);
        //                AppConnect.modeldb.SaveChanges();
        //                MessageBox.Show("Товар успешно удален!",
        //                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        //                RefreshProducts();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show($"Ошибка удаления: {ex.Message}",
        //                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        //        }
        //    }
        //}

        private void listProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedProduct = listProduct.SelectedItem as Product;
            if (selectedProduct != null)
            {
            }
        }

        private void TextSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (TextSearch.Text == "Поиск...")
            {
                TextSearch.Text = "";
            }
        }

        private void TextSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextSearch.Text))
            {
                TextSearch.Text = "Поиск...";
            }
        }

        private void btnExit(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ComboFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void TextSearch_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
