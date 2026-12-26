using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sagdiev_Autoservice
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {

        
        private Service _currentService = new Service();

        public AddEditPage(Service SelectedService)
        {
            InitializeComponent();

            if (SelectedService != null)
            {
                _currentService = SelectedService;
            }
                

            DataContext = _currentService;
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentService.Title))
                errors.AppendLine("Укажите название услуги");
            if (_currentService.Cost <= 0)
                errors.AppendLine("Укажите стоимость услуги");
            if (_currentService.Discount < 0 || _currentService.Discount >= 100)
            {
                errors.AppendLine("Укажите скидку от 0 до 99");
            }

            if (_currentService.DurationIn <= 0 || _currentService.DurationIn > 600)
                errors.AppendLine("Длительность не может быть меньше 1 или больше 240 минут");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            var context = Сагдиев_АвтосервисEntities.GetContext();
            var allServices = context.Service.Where(p => p.Title == _currentService.Title && p.ID!=_currentService.ID).ToList();

            if (allServices.Count > 0)
            {
                MessageBox.Show("Уже существует такая услуга");
                return;
            }

            if (_currentService.ID == 0)
            {
                Сагдиев_АвтосервисEntities.GetContext().Service.Add(_currentService);
            }

            try
            {
                Сагдиев_АвтосервисEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
