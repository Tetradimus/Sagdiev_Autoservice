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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sagdiev_Autoservice
{
    /// <summary>
    /// Логика взаимодействия для SignUpPage.xaml
    /// </summary>
    /// 
   
    public partial class SignUpPage : Page
    {
        private Service _currentService = new Service();

        public SignUpPage(Service SelectedService)
        {
            InitializeComponent();

            if (SelectedService != null)
                this._currentService = SelectedService;

            DataContext = _currentService;

            var _currentClient = Сагдиев_АвтосервисEntities.GetContext().Client.ToList();
            ComboClient.ItemsSource = _currentClient;
        }

        private ClientService _currentClientService = new ClientService();

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (ComboClient.SelectedItem == null)
                errors.AppendLine("Укажите ФИО клиента");

            if (StartDate.Text == "")
                errors.AppendLine("Укажите дату услуги");

            if (TBStart.Text == "")
                errors.AppendLine("Укажите время начала услуги");

            
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            _currentClientService.ClientID = ComboClient.SelectedIndex + 1;
            _currentClientService.ServiceID = _currentService.ID;
            _currentClientService.StartTime = Convert.ToDateTime(StartDate.Text + " " + TBStart.Text);

            if (_currentClientService.ID == 0)
                Сагдиев_АвтосервисEntities.GetContext().ClientService.Add(_currentClientService);

            try
            {
                Сагдиев_АвтосервисEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }


        private bool proverka(string s)
        {
           

            for(int i = 0; i < s.Length - 1;i++)
            {
                
                if (i == 2)
                {
                    if( s[2] == ':') continue;
                    else if (s[2] != ':') return false;
                }     

                try
                {
                    char el = s[i];
                    int a = int.Parse(el.ToString());
                }
                catch
                {
                    //буквы, символы
                    return false;
                }
            }

            try
            {
                if (s.Length == 1)
                {
                    char el = s[0];
                    int firstHour = int.Parse(el.ToString());
                    if (firstHour > 2) return false; //если больше двух дясятка часов
                }

                if (s.Length == 2)
                {
                    char el = s[1];
                    int firstHour = int.Parse(s[0].ToString());
                    int secondHour = int.Parse(el.ToString());
                    if (secondHour > 3 && firstHour == 2) return false;//если 24+ часа
                }

                if (s.Length == 4)
                {
                    char el = s[3];
                    int firstMin = int.Parse(el.ToString());
                    if (firstMin > 5)return false;//больше 59 минут
                }
            }
            catch
            {
                return false;
            }

            return true;
        }
        private void TBStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            string s = TBStart.Text;

            if (proverka(s))
            {
                
                if (s.Length < 5)
                {
                    TBEnd.Text = "";

                }
                else
                {
                    string[] start = s.Split(new char[] { ':' });
                    int startHour = Convert.ToInt32(start[0].ToString()) * 60;
                    int startMin = Convert.ToInt32(start[1].ToString());

                    int sum = startHour + startMin + _currentService.DurationIn;

                    int EndHour = sum / 60;
                    int EndMin = sum % 60;
                    if (EndHour > 23)
                    {
                        int newHour = 0;
                        while (EndHour > 24)
                        {
                            EndHour--;
                            newHour++;
                        }
                        EndHour = newHour;
                    }

                    if (EndMin < 10)
                        s = EndHour.ToString() + ":" + "0" + EndMin.ToString();
                    else
                        s = EndHour.ToString() + ":" + EndMin.ToString();
                    TBEnd.Text = s;
                }

                if (s.Length > 4)
                {
                    TBStart.IsReadOnly = true;
                }
            }
            else
            {
                TBStart.Text = "";        
                MessageBox.Show("Недопустимый ввод");
                
            }
           

        }
    }
}
