using System.Windows;
using Microsoft.Win32;
using ViewModels;

namespace WpfView
{
    public partial class MainWindow : View
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ChooseImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";

            if (dialog.ShowDialog() == true && DataContext is AgentViewModel viewModel)
                viewModel.Editor.ImageFile = dialog.FileName;
        }

        private void DeleteAgent_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is AgentViewModel viewModel)
            {
                if (viewModel.Editor.Id == 0 ||
                    MessageBox.Show("Удалить " + viewModel.Editor.Name + "?", "Архив агентов",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    viewModel.DeleteCommand.Execute(null);
                }
            }
        }
    }
}
