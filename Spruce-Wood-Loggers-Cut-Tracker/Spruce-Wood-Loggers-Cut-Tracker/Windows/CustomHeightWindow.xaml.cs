using System.Windows;
using System.Windows.Controls;

/**
 * CustomHeightWindow
 * 
 * Window that allows the user to select a custom height for a cut entry
 */

namespace Spruce_Wood_Loggers_Cut_Tracker
{
    /// <summary>
    /// Interaction logic for CustomHeightWindow.xaml
    /// </summary>
    public partial class CustomHeightWindow : Window
    {
        private int selectedHeight;

        public CustomHeightWindow()
        {
            InitializeComponent();
        }

        private void PiecesTallClose_Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.DialogResult = false;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error closing Custom Height Window: {ex.Message}\n\nApplication may need to be restarted.",
                    "Window Closing Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void HeightButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var textBlock = button!.Content as TextBlock;

                this.selectedHeight = int.Parse(textBlock!.Text);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing custom height: {ex.Message}\n\nApplication may need to be restarted.",
                    "Program Processing Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        public int getSelectedHeight()
        {
            return selectedHeight;
        }
    }
}
