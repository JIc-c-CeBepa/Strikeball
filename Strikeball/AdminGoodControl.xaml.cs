using StrikeBall.Core.Model;
using System.Windows.Controls;
using System.Windows.Input;

namespace Strikeball
{
    /// <summary>
    /// Логика взаимодействия для AdminGoodControl.xaml
    /// </summary>
    public partial class AdminGoodControl : UserControl
    {
        public event EventHandler<Good> ReductGoodClicked;
        public AdminGoodControl()
        {
            InitializeComponent();
        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is Good good)
                ReductGoodClicked?.Invoke(this, good);
        }
    }
}
