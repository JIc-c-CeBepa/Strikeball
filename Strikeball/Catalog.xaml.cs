using Strikeball.Api.DTO;
using StrikeBall.Core.Model;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для Catalog.xaml
    /// </summary>
    public partial class Catalog : Window
    {
        public static int idUser;

        List<Good> goods = new List<Good>();

        public Catalog()
        {
            InitializeComponent();
            DataContext = this;
            LoadGoods();
            LoadFilters();
            
            //LoadImage(15);
        }

        public Catalog(int idUser) : this()
        {
            Catalog.idUser = idUser;
            Amount();
        }

        public void LoadImage(int i)
        {
            string imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\res\golograf.png");
            imagePath = System.IO.Path.GetFullPath(imagePath);
            byte[] imageBytes = File.ReadAllBytes(imagePath);
            var goods = StrikeballContext.Instance.Goods.ToList();

            goods[i].ImageGood = imageBytes;

            StrikeballContext.Instance.SaveChanges();

        }

        public BitmapImage ConvertToImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            using var ms = new MemoryStream(bytes);
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = ms;
            image.EndInit();
            return image;
        }

        public async Task<List<Good>> LoadGoodsAsync()
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("http://localhost:3000/");


            HttpResponseMessage responce = await client.GetAsync("api/Good");
            responce.EnsureSuccessStatusCode();
            string json = await responce.Content.ReadAsStringAsync();

            JsonSerializerOptions options = new()
            {
                PropertyNameCaseInsensitive = true,
            };

            return JsonSerializer.Deserialize<List<Good>>(json, options);


        }

        private async void LoadGoods()
        {
            goods = await LoadGoodsAsync();
            ListViewGoods.Items.Clear();
            ListViewGoods.ItemsSource = goods;
        }

        private void Label_MouseDown(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("SSIIIIKE");
        }



        private void profileClick_MouseDown(object sender, MouseButtonEventArgs e)
        {
            new Profile(idUser).Show();
            this.Close();
        }
        private async void Amount()
        {
            var responce = await StrikeballContext.HttpClient.GetAsync(
                $"http://localhost:3000/api/Cart/getCardItemsByUser?idUser={idUser}");

            var json = await responce.Content.ReadAsStringAsync();

            var cartItems = JsonSerializer.Deserialize<List<CartItemDTO>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            int amount = 0;
            foreach (var cartItem in cartItems) 
            {
                amount += cartItem.Amount;
            }
            AmountInCart.Content = $"Количество в корзине:{amount}";
        }
        public async void GoodControl_AddToCartClicked(object sender, Good good)
        {
            int id = idUser;
            if (good.AmountOnStorage == 0 || good.Active == false)
            {
                MessageBox.Show("к сожалению выбранный вами товар сейчас не досутпен");
                return;
            }
            HttpClient httpClient = new HttpClient();
            HttpResponseMessage response = await httpClient.PostAsync(
                $"http://localhost:3000/api/Cart/AddItemsByUser?idUser={id}&goodId={good.IdGood}", null);

            if (response.IsSuccessStatusCode)
                MessageBox.Show($"Товар {good.NameGood} добавлен в корзину!");
            else
                MessageBox.Show($"Ошибка при добавлении: {response.StatusCode}");

            var responce = await StrikeballContext.HttpClient.GetAsync(
                 $"http://localhost:3000/api/Cart/getCardItemsByUser?idUser={idUser}");

            var json = await responce.Content.ReadAsStringAsync();

            var cartItems = JsonSerializer.Deserialize<List<CartItemDTO>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            int amount = 0;
            foreach (var cartItem in cartItems)
            {
                amount += cartItem.Amount;
            }
            AmountInCart.Content = $"Количество в корзине:{amount}";
        }

        private void resetFilters_MouseDown(object sender, MouseButtonEventArgs e)
        {
            LoadGoods();
        }

        private void PriceTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MinPriceTextBox.Text))
                MinPricePlaceholder.Visibility = Visibility.Visible;
            else
                MinPricePlaceholder.Visibility = Visibility.Collapsed;
        }


        private void ApplyFilters()
        {
            

            var selectedCategories = CategoriesList.Items
                .OfType<string>()
                .Where(c =>
                {
                    var container = (ContentPresenter)CategoriesList.ItemContainerGenerator.ContainerFromItem(c);
                    var checkbox = container.ContentTemplate.FindName("CatrgoriesCheckBox", container) as CheckBox;
                    return checkbox?.IsChecked == true;
                })
                .ToList();

            double.TryParse(MinPriceTextBox.Text, out double min);
            double.TryParse(MaxPriceTextBox.Text, out double max);
            

            LoadProducts(
                category: selectedCategories.FirstOrDefault(),
                minPrice: min > 0 ? min : null,
                maxPrice: max > 0 ? max : null
                
            );
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {


            foreach (var item in CategoriesList.Items)
            {
                var container = CategoriesList.ItemContainerGenerator.ContainerFromItem(item);

                if (container != null)
                {
                    var checkBox = FindVisualChild<CheckBox>(container);
                    if (checkBox != null)
                        checkBox.IsChecked = false;
                }
            }

            MinPriceTextBox.Text = "";
            MaxPriceTextBox.Text = "";
            

            LoadProducts();
        }

        private static T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T t)
                    return t;

                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }

            return null;
        }

        private void ApplyFilters_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private async void LoadFilters()
        {
            try
            {
                using var http = new HttpClient();

                
                var categories = await http.GetFromJsonAsync<List<string>>("http://localhost:3000/api/Good/categories");
                CategoriesList.ItemsSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки фильтров: " + ex.Message);
            }
        }

        private async void LoadProducts(string? category = null, string? producer = null,
                                        double? minPrice = null, double? maxPrice = null,
                                        string? sort = null)
        {
            try
            {
                using var http = new HttpClient();
                string url = $"http://localhost:3000/api/Good/filter?category={category}&producer={producer}&min={minPrice}&max={maxPrice}&sort={sort}";

                var products = await http.GetFromJsonAsync<List<Good>>(url);

                ListViewGoods.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        private void cartClick_MouseDown(object sender, MouseButtonEventArgs e)
        {
            new UserCart(Catalog.idUser).Show();
            this.Close();
        }
    }
}
