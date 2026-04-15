using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PracticeWork6_New
{
    public partial class Form1 : Form
    {
        // Поля для роботи з базою та даними
        private AppDbContext dbContext;
        private BindingList<Plant> plantsList;

        public Form1()
        {
            InitializeComponent();
        }

        // Головний метод завантаження форми
        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Ініціалізуємо контекст бази
            dbContext = new AppDbContext();

            // 2. Створюємо базу даних, якщо вона ще не існує
            dbContext.Database.EnsureCreated();

            // 3. Завантажуємо дані з таблиці Plants у локальну пам'ять
            dbContext.Plants.Load();

            // 4. Створюємо BindingList — це "розумний" список, який 
            // сам оновлює інтерфейс при зміні даних
            plantsList = dbContext.Plants.Local.ToBindingList();

            // 5. ПРИВ'ЯЗКА ДАНИХ (Data Binding)

            // На tabPage3 (твій пульт керування):
            listBox1.DataSource = plantsList;
            listBox1.DisplayMember = "Name";

            comboBox1.DataSource = plantsList;
            comboBox1.DisplayMember = "Name";

            // На tabPage1 (таблиця):
            dataGridView1.DataSource = plantsList;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
        }

        // Кнопка "ДОДАТИ" (на tabPage3)
        private void button1_Click(object sender, EventArgs e)
        {
            var newPlant = new Plant
            {
                Name = "Нова рослина",
                Species = "Невідомий вид",
                GrowingConditions = "Сонячне місце",
                FloweringPeriod = "Літо",
                WaterRequirement = 1
            };

            // Додаємо в список (воно автоматично з'явиться в ListBox і DataGridView)
            plantsList.Add(newPlant);

            // Зберігаємо в реальну базу SQL
            dbContext.SaveChanges();
        }

        // Кнопка "РЕДАГУВАТИ" (на tabPage3)
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Plant selected)
            {
                selected.Name += " (Змінено)";

                dbContext.SaveChanges();

                // Перемальовуємо дані на формі
                plantsList.ResetBindings();
            }
        }

        // Кнопка "ВИДАЛИТИ" (на tabPage3)
        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Plant selected)
            {
                plantsList.Remove(selected);
                dbContext.SaveChanges();
            }
        }

        // Подія перемикання вкладок для оновлення ListView (на tabPage2)
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Якщо вибрано другу вкладку (індекс 1)
            if (tabControl1.SelectedIndex == 1)
            {
                UpdateListView();
            }
        }

        // Метод для ручного оновлення ListView
        private void UpdateListView()
        {
            listView1.Items.Clear();

            // Якщо колонок ще немає — створюємо їх
            if (listView1.Columns.Count == 0)
            {
                listView1.View = View.Details; // Робимо вигляд таблиці
                listView1.Columns.Add("Назва", 150);
                listView1.Columns.Add("Вид", 120);
                listView1.Columns.Add("Полив (л)", 80);
            }

            foreach (var plant in plantsList)
            {
                var item = new ListViewItem(plant.Name);
                item.SubItems.Add(plant.Species);
                item.SubItems.Add(plant.WaterRequirement.ToString());
                listView1.Items.Add(item);
            }
        }
    }
}