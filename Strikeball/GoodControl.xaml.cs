using StrikeBall.Core.Model;
using System.Windows;
using System.Windows.Controls;


namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для GoodControl.xaml
    /// </summary>
    public partial class GoodControl : UserControl
    {
        public event EventHandler<Good> AddToCartClicked;
        public GoodControl()
        {
            InitializeComponent();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is Good good)
                AddToCartClicked?.Invoke(this, good);
            //int id = Catalog.idUser;

            //HttpClient httpClient = new HttpClient();
            //var a = new
            //{
            //    idUser = id,
            //    goodId = 1
            //};

            //StringContent content = new(JsonSerializer.Serialize(a), Encoding.UTF8, "text/plain");

            //HttpResponseMessage responce = await httpClient.PostAsync("http://localhost:3000/api/Cart/AddItemsByUser", content);
            
            

            
            
        }

    }
}
