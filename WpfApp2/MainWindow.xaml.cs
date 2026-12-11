using System.Diagnostics.Eventing.Reader;
using System.Data;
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
using WpfApp2.Models;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var books = new List<Book>
            {
                new Book("Капитанская дочка", "А. С. Пушкин"),
                new Book("Ревизор", "Н. В. Гоголь"),
                new Book("Отцы и дети", "И. С. Тургенев")
            };

            var bookTable = new DataTable();
            bookTable.Columns.Add("Название");
            bookTable.Columns.Add("Автор");

            foreach (Book book in books)
            {
                ClientPanel.Items.Add($"{book.Title} - {book.Author}");
                bookTable.Rows.Add(book.Title, book.Author);
            }

            EmployeePanel.ItemsSource = bookTable.DefaultView;
        }

        Client client = new Client("client", "client123");
        Employee employee = new Employee("employee", "employee123");
        

        private void LogIn_Btn_Click(object sender, RoutedEventArgs e)
        {
            var login = LogBlock.Text;
            var password = PassBlock.Password;

            bool clientLoggedIn = client.Auth(login, password);
            bool employeeLoggedIn = employee.Auth(login, password);

            if (clientLoggedIn)
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                ClientPanel.Visibility = Visibility.Visible;
                Console.WriteLine("success: ur role is client");
            }
            else if (employeeLoggedIn) 
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                EmployeePanel.Visibility = Visibility.Visible;
                Console.WriteLine("success: ur role is eployee");
            }
            else
            {
                Console.WriteLine("denied: ur log & pass is bad");
            }
        }
    }
}
