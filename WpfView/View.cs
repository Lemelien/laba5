using System.Windows;
using ViewModels;

namespace WpfView
{
    public class View : Window
    {
        public void SetViewModel(ViewModel viewModel)
        {
            DataContext = viewModel;
        }
    }
}
