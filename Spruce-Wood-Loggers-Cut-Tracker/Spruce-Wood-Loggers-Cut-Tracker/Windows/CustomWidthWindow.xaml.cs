using System.Windows;
using System.Windows.Controls;

/**
 * CustomWidthWindow
 * 
 * Window that allows the user to select a custom width for a cut entry
 */

namespace Spruce_Wood_Loggers_Cut_Tracker
{
    /// <summary>
    /// Interaction logic for CustomWidthWindow.xaml
    /// </summary>
    public partial class CustomWidthWindow : Window
    {
        private int selectedWidth;

        public CustomWidthWindow()
        {
            InitializeComponent();
        }

        private void PiecesWideClose_Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.DialogResult = false;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error closing Custom Width Window: {ex.Message}\n\nApplication may need to be restarted.",
                    "Window Closing Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

        }

        private void WidthButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var textBlock = button!.Content as TextBlock;

                this.selectedWidth = int.Parse(textBlock!.Text);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing custom width: {ex.Message}\n\nApplication may need to be restarted.",
                    "Program Processing Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        public int getSelectedWidth()
        {
            return selectedWidth;
        }
    }
}
