using System;
using System.Windows.Forms;

namespace EnergoVentApp
{
    public partial class FormAdd : Form
    {
        public FormAdd()
        {
            InitializeComponent();
            completionDatePicker.Enabled = false;
            cmbStatus.SelectedIndex = 0; // "Новый" по умолчанию
        }

        private void chkHasCompletionDate_CheckedChanged(object sender, EventArgs e)
        {
            completionDatePicker.Enabled = chkHasCompletionDate.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show("Введите номер заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Введите наименование клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTotalAmount.Text))
            {
                MessageBox.Show("Введите сумму заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalAmount;
            if (!decimal.TryParse(txtTotalAmount.Text, out totalAmount))
            {
                MessageBox.Show("Сумма должна быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Формируем SQL-запрос
            string completionDateValue = chkHasCompletionDate.Checked
                ? $"'{completionDatePicker.Value:yyyy-MM-dd}'"
                : "NULL";

            string query = $@"
                INSERT INTO Orders (OrderNumber, ClientName, OrderDate, CompletionDate, Status, TotalAmount, Description)
                VALUES (
                    '{txtOrderNumber.Text.Replace("'", "''")}',
                    '{txtClientName.Text.Replace("'", "''")}',
                    '{orderDatePicker.Value:yyyy-MM-dd}',
                    {completionDateValue},
                    '{cmbStatus.SelectedItem}',
                    {totalAmount.ToString().Replace(",", ".")},
                    '{txtDescription.Text.Replace("'", "''")}'
                )";

            try
            {
                DatabaseHelper.ExecuteNonQuery(query);
                MessageBox.Show("Заказ успешно добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}