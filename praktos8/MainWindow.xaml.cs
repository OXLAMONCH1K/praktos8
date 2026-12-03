using System;
using System.Windows;

namespace Practical8
{
    struct Employee
    {
        public string Fio;
        public string Pol;
        public string Dolzhnost;
        public int Stazh;
        public double Oklad;
        public override string ToString()
        {
            return Fio + " | " + Pol + " | " + Dolzhnost +
                   " | стаж: " + Stazh + " | оклад: " + Oklad;
        }
    }

    public partial class MainWindow : Window
    {
        Employee[] employees = new Employee[7];
        int count = 0;

        public MainWindow()
        {
            InitializeComponent();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (count == 7)
            {
                MessageBox.Show("Уже добавлено 7 сотрудников.");
                return;
            }

            int stazh;
            double oklad;

            if (txtFio.Text == "" || txtPol.Text == "" ||
                txtDolzhnost.Text == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (!int.TryParse(txtStazh.Text, out stazh) || stazh < 0 ||
                !double.TryParse(txtOklad.Text, out oklad) || oklad < 0)
            {
                MessageBox.Show("Введите правильные стаж и оклад.");
                return;
            }
            employees[count].Fio = txtFio.Text;
            employees[count].Pol = txtPol.Text;
            employees[count].Dolzhnost = txtDolzhnost.Text;
            employees[count].Stazh = stazh;
            employees[count].Oklad = oklad;
            listBox1.Items.Add(employees[count].ToString());
            count++;
            txtFio.Text = "";
            txtPol.Text = "";
            txtDolzhnost.Text = "";
            txtStazh.Text = "";
            txtOklad.Text = "";
        }
        private void Average_Click(object sender, RoutedEventArgs e)
        {
            if (count < 7)
            {
                MessageBox.Show("Сначала добавьте 7 сотрудников.");
                return;
            }

            double sum = 0;

            for (int i = 0; i < employees.Length; i++)
            {
                sum = sum + employees[i].Oklad;
            }

            double average = sum / employees.Length;

            MessageBox.Show("Средний оклад: " + average.ToString("F2"));
        }
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Разработчик: Бучмеюк Михаил\n" +
                "Практическая работа №8, вариант 5\n\n" +
                "Заполнить таблицу со списком сотрудников на 7 человек " +
                "с полями: ФИО, пол, должность, стаж работы, оклад. " +
                "Вывести результат на экран. Вывести средний оклад."
            );
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
