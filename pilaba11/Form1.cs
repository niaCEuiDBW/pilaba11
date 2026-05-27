using pilaba11;
using System;
using System.Windows.Forms;

namespace pilaba11
{
    public partial class Form1 : Form
    {
        private TrainManager manager = new TrainManager();
        private string fileStorage = "trains.dat";

       
        private DataGridView dgv;
        private TextBox txtDest, txtNum, txtTime, txtSearchNum;
        private Button btnAdd, btnSortNum, btnSortDest, btnSearch, btnSave, btnLoad, btnRunTests;

        public Form1()
        {
            InitializeComponentLayout();
            UpdateDataGrid();
        }

       
        private void InitializeComponentLayout()
        {
            this.Text = "Лабораторная работа №11 - Поезда";
            this.Size = new System.Drawing.Size(750, 480);
            this.StartPosition = FormStartPosition.CenterScreen;

           
            dgv = new DataGridView { Location = new System.Drawing.Point(15, 15), Size = new System.Drawing.Size(420, 400), AutoGenerateColumns = true, ReadOnly = true };
            this.Controls.Add(dgv);

            int startX = 450;
            Label lbl1 = new Label { Text = "Назначение:", Location = new System.Drawing.Point(startX, 15), Size = new System.Drawing.Size(100, 20) };
            txtDest = new TextBox { Location = new System.Drawing.Point(startX + 110, 15), Size = new System.Drawing.Size(150, 20) };

            Label lbl2 = new Label { Text = "Номер поезда:", Location = new System.Drawing.Point(startX, 45), Size = new System.Drawing.Size(100, 20) };
            txtNum = new TextBox { Location = new System.Drawing.Point(startX + 110, 45), Size = new System.Drawing.Size(150, 20) };

            Label lbl3 = new Label { Text = "Время отпр.:", Location = new System.Drawing.Point(startX, 75), Size = new System.Drawing.Size(100, 20) };
            txtTime = new TextBox { Location = new System.Drawing.Point(startX + 110, 75), Size = new System.Drawing.Size(150, 20) };

            this.Controls.AddRange(new Control[] { lbl1, txtDest, lbl2, txtNum, lbl3, txtTime });

    
            btnAdd = new Button { Text = "Добавить в массив", Location = new System.Drawing.Point(startX, 110), Size = new System.Drawing.Size(260, 30) };
            btnAdd.Click += BtnAdd_Click;

            btnSortNum = new Button { Text = "Сортировать по номерам", Location = new System.Drawing.Point(startX, 150), Size = new System.Drawing.Size(260, 30) };
            btnSortNum.Click += (s, e) => { manager.SortByNumber(); UpdateDataGrid(); };

            btnSortDest = new Button { Text = "Сортировать по назначению", Location = new System.Drawing.Point(startX, 190), Size = new System.Drawing.Size(260, 30) };
            btnSortDest.Click += (s, e) => { manager.SortByDestination(); UpdateDataGrid(); };

   
            Label lblSearch = new Label { Text = "Поиск по №:", Location = new System.Drawing.Point(startX, 240), Size = new System.Drawing.Size(80, 20) };
            txtSearchNum = new TextBox { Location = new System.Drawing.Point(startX + 90, 240), Size = new System.Drawing.Size(80, 20) };
            btnSearch = new Button { Text = "Найти", Location = new System.Drawing.Point(startX + 180, 237), Size = new System.Drawing.Size(80, 25) };
            btnSearch.Click += BtnSearch_Click;

            this.Controls.AddRange(new Control[] { btnAdd, btnSortNum, btnSortDest, lblSearch, txtSearchNum, btnSearch });

   
            btnSave = new Button { Text = "Сохранить в файл", Location = new System.Drawing.Point(startX, 290), Size = new System.Drawing.Size(260, 30) };
            btnSave.Click += (s, e) => { manager.SaveToFile(fileStorage); MessageBox.Show("Данные сериализованы в файл!"); };

            btnLoad = new Button { Text = "Считать и добавить из файла", Location = new System.Drawing.Point(startX, 330), Size = new System.Drawing.Size(260, 30) };
            btnLoad.Click += (s, e) => { manager.LoadFromFile(fileStorage); UpdateDataGrid(); MessageBox.Show("Данные успешно считаны и внедрены в текущий массив!"); };

            btnRunTests = new Button { Text = "Запустить Модульные Тесты", Location = new System.Drawing.Point(startX, 385), Size = new System.Drawing.Size(260, 35), BackColor = System.Drawing.Color.LightGreen };
            btnRunTests.Click += (s, e) => { MessageBox.Show(TrainManager.RunSelfTests(), "Тестирование"); };

            this.Controls.AddRange(new Control[] { btnSave, btnLoad, btnRunTests });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string dest = txtDest.Text;
                int num = int.Parse(txtNum.Text);
                string time = txtTime.Text;

                manager.AddTrain(new Train(dest, num, time));
                UpdateDataGrid();

                txtDest.Clear(); txtNum.Clear(); txtTime.Clear();
            }
            catch
            {
                MessageBox.Show("Заполните корректно все поля! Номер поезда должен быть числом.");
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSearchNum.Text, out int num))
            {
                Train tr = manager.FindByNumber(num);
                if (tr != null)
                    MessageBox.Show(string.Format("Поезд найден!\nПункт назначения: {0}\nВремя отправления: {1}", tr.Destination, tr.DepartureTime), "Результат поиска");
                else
                    MessageBox.Show("Поезд с таким номером не найден.", "Увы");
            }
            else
            {
                MessageBox.Show("Введите корректный номер для поиска.");
            }
        }

        private void UpdateDataGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = manager.Trains;
        }
    }
}