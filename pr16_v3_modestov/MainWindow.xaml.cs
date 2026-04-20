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
 
using System.IO;
using System.Collections.ObjectModel;


namespace pr16_v3_modestov
{
    // Класс модели данных
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
    }

    public partial class MainWindow : Window
    {
         
        private ObservableCollection<Student> students = new ObservableCollection<Student>();
        private List<string> groups = new List<string> { "P-22", "P-23", "IS-11" };

        public MainWindow()
        {
            InitializeComponent();
            dgStudents.ItemsSource = students;
            cbGroups.ItemsSource = groups;
            cbGroups.SelectedIndex = 0;
        }

         
        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                students.Add(new Student
                {
                    Name = txtLastName.Text.Trim(),
                    Group = cbGroups.SelectedItem.ToString()
                });
                txtLastName.Clear();
            }
        }

       
        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem is Student selectedStudent)
            {
                students.Remove(selectedStudent);
            }
            else
            {
                MessageBox.Show("Выберите студента для удаления", "Уведомление");
            }
        }

        
        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string filter = txtSearch.Text.ToLower();
            var filtered = students.Where(s => s.Name.ToLower().Contains(filter)).ToList();
            dgStudents.ItemsSource = filtered;
        }
         
        private void SortByName_Click(object sender, RoutedEventArgs e)
        {
            var sorted = students.OrderBy(s => s.Name).ToList();
            RefreshData(sorted);
        }

 
        private void SortByGroup_Click(object sender, RoutedEventArgs e)
        {
            var sorted = students.OrderBy(s => s.Group).ThenBy(s => s.Name).ToList();
            RefreshData(sorted);
        }

      
        private void RefreshData(List<Student> list)
        {
            dgStudents.ItemsSource = null;
            dgStudents.ItemsSource = list;
        }
         
        private void ExportCSV_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var lines = students.Select(s => $"{s.Name};{s.Group}");
                File.WriteAllLines("students.csv", new[] { "Name;Group" }.Concat(lines));
                MessageBox.Show("Данные успешно экспортированы в students.csv", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
