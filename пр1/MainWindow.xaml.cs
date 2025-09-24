using Microsoft.Win32;
using System.Data;
using System.IO;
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
using VisualArray1;



namespace пр1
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
        public int[] mas;

        private void dataGrid_CelleditEnding(object sender, DataGridCellEditEndingEventArgs e) //не работает
        {
            int indexColumn = e.Column.DisplayIndex;

            mas[indexColumn] = Convert.ToInt32(((TextBox)e.EditingElement).Text);
        }

        private void btnFill_Click(object sender, RoutedEventArgs e)
        {
            bool f1;int n;
            f1 = int.TryParse(tbKol.Text, out n);
            if (f1 == true)
            {
                LibMas.Massiv.FillMas(out mas, n);
                dataGrid.ItemsSource = VisualArray.ToDataTable(mas).DefaultView;
            }
            else MessageBox.Show("Введите число");
        }

        private void btnCalc_Click(object sender, RoutedEventArgs e) //он что то считает, и это вроде правильно
        {
            if (mas != null)
            {
                int n = LibCalc.CalcDifMas.DiffMas(mas);
                tbRez.Text = n.ToString();
            }
            else MessageBox.Show("Заполните массив");

        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = null;
            mas = null;
            tbRez.Text = null;
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Разработчик: Алехина Дарья \nГруппа ИСП-31 \nВвести n целых чисел(>0 или <0). Найти разницу чисел. Результат вывести на экран");
        }

        private void miSave_Click(object sender, RoutedEventArgs e)
        {
            LibMas.Massiv.SaveMas(mas);
        }

        private void miOpen_Click(object sender, RoutedEventArgs e)
        {
            LibMas.Massiv.OpenMas(ref mas);
            dataGrid.ItemsSource = VisualArray.ToDataTable(mas).DefaultView;
        }
    }
}
//программа крутая, и теперь она работает правильно