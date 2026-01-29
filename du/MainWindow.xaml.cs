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

namespace du
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        int indexovanie = 0;
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if ( TaskInput.Text.Length >= 1)
            {
               

                tasky1.Children.Add(new CheckBox
                {

                    Content = ($"  {TaskInput.Text}"),
                    Margin = new Thickness(5)




                });
                indexovanie++;
                TaskInput.Clear();
            }
            else
            {
                MessageBox.Show("You Have To Write Something First");
            }


            
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if  (TaskInput.Text == null || TaskInput.Text.Length < 0 || TaskInput.Text.Length > indexovanie)

            {
                MessageBox.Show("Keep in mind that deleting works by picking a number, like if line 0 says 'do homework', pick 0 then click delete.");
                TaskInput.Clear();
                
            }
            else
            {
                string removetext = TaskInput.Text;
                int remove = int.Parse(removetext);


                tasky1.Children.RemoveAt(remove);
                indexovanie --;
                TaskInput.Clear();
            }
        }
    }
}