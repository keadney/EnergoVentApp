using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EnergoVentApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Приветствие
            this.Text = $"Система учёта заказов ООО «ЭнергоВент»";
            lblWelcome.Text = $"Добро пожаловать, {UserManager.CurrentUserFullName}!";
            lblRole.Text = $"Роль: {UserManager.CurrentUserRole}";

            // Заполняем выпадающий список статусов
            cmbStatus.Items.AddRange(new string[] { "Все", "Новый", "В работе", "Выполнен" });
            cmbStatus.SelectedIndex = 0;

            // Права доступа
            ApplyPermissions();

            // Загружаем данные
            LoadOrders();
        }

        // Разграничение прав
        private void ApplyPermissions()
        {
            switch (UserManager.CurrentUserRole)
            {
                case "Admin":
                    btnAdd.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = true;
                    btnUsers.Visible = true;
                    break;

                case "Manager":
                    btnAdd.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = false;
                    btnUsers.Visible = false;
                    break;

                case "Master":
                    btnAdd.Enabled = false;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnUsers.Visible = false;
                    break;
            }
        }

        // Загрузка данных (объединённый метод с поддержкой фильтров)
        private void LoadOrders(string search = "", string status = "")
        {
            string query = @"SELECT 
                o.Id, o.OrderNumber, o.ClientName, 
                FORMAT(o.OrderDate, 'dd.MM.yyyy') AS OrderDate,
                FORMAT(o.CompletionDate, 'dd.MM.yyyy') AS CompletionDate,
                o.Status, o.TotalAmount, o.Description,
                u.FullName AS CreatedBy,
                m.FullName AS AssignedMaster
            FROM Orders o
            LEFT JOIN Users u ON o.CreatedByUserId = u.UserId
            LEFT JOIN Users m ON o.AssignedMasterId = m.UserId
            WHERE 1=1";

            var parameters = new System.Collections.Generic.List<SqlParameter>();

            // Поиск по тексту
            if (!string.IsNullOrEmpty(search))
            {
                query += @" AND (o.ClientName LIKE @Search 
                           OR o.OrderNumber LIKE @Search 
                           OR o.Description LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", $"%{search}%"));
            }

            // Фильтр по статусу
            if (!string.IsNullOrEmpty(status) && status != "Все")
            {
                query += " AND o.Status = @Status";
                parameters.Add(new SqlParameter("@Status", status));
            }

            query += " ORDER BY o.OrderDate DESC";

            dataGridViewOrders.DataSource = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
            dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        // Кнопка "Найти"
        private void btnFind_Click(object sender, EventArgs e)
        {
            LoadOrders(txtSearch.Text.Trim(), cmbStatus.SelectedItem?.ToString());
        }

        // Кнопка "Сбросить"
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;
            LoadOrders();
        }

        // Кнопка "Обновить"
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;
            LoadOrders();
        }

        // Кнопка "Добавить"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormAdd formAdd = new FormAdd();
            if (formAdd.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
            }
        }

        // Кнопка "Редактировать"
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["Id"].Value);
            FormEdit formEdit = new FormEdit(id);
            if (formEdit.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
            }
        }

        // Кнопка "Удалить"
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["Id"].Value);
            string orderNumber = dataGridViewOrders.CurrentRow.Cells["OrderNumber"].Value.ToString();

            DialogResult result = MessageBox.Show($"Удалить заказ {orderNumber}?", "Подтверждение",
                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM Orders WHERE Id = @Id";
                SqlParameter[] parameters = { new SqlParameter("@Id", id) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                LoadOrders();
            }
        }

        // Кнопка "Выйти"
        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserManager.Logout();
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
        }

        // Кнопка "Пользователи" (только для Admin)
        private void btnUsers_Click(object sender, EventArgs e)
        {
            DataTable users = UserManager.GetAllUsers();
            string userList = "Список пользователей:\n\n";
            foreach (DataRow row in users.Rows)
            {
                userList += $"{row["Login"]} — {row["Role"]} — {row["FullName"]}\n";
            }
            MessageBox.Show(userList, "Пользователи системы", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridViewOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Оставлено как есть
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Оставлено как есть
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
            // Оставлено как есть
        }
    }
}