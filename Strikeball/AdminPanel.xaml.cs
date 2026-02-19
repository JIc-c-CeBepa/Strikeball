using StrikeBall.Core.Model;
using System.Windows;
using System.Windows.Input;

namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для AdminPanel.xaml
    /// </summary>
    public partial class AdminPanel : Window
    {
        public int UserId { get; set; }
        public AdminPanel(int UserId)
        {
            InitializeComponent();
            this.UserId = UserId;

        }


        private async void ProductsLabel_MouseDown(object sender, MouseButtonEventArgs e)
        {

            MainContent.ItemsSource = null;
            var goods = await  new Strikeball.Catalog().LoadGoodsAsync();
            MainContent.ItemsSource = goods;
        }

        

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            new AdminEditGood(null).ShowDialog();
        }



        public void ReductProductButton_Click(object sender, Good e)
        {
            new AdminEditGood(e).ShowDialog();
        }

        private async void UpdateProductButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.ItemsSource = null;
            var goods = await new Strikeball.Catalog().LoadGoodsAsync();
            MainContent.ItemsSource = goods;
        }
    }
}
