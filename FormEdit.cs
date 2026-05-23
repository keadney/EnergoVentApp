using System;
using System.Data;
using System.Windows.Forms;

namespace EnergoVentApp
{
    public partial class FormEdit : Form
    {
        private int orderId;

        public FormEdit(int id)
        {
            InitializeComponent();
            orderId = id;
            completionDatePicker.Enabled = false;
            LoadOrderData();
        }

        private void LoadOrderData()
        {
            string query = $"SELECT * FROM Orders WHERE Id = {orderId}";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtOrderNumber.Text = row["OrderNumber"].ToString();
                txtClientName.Text = row["ClientName"].ToString();
                orderDatePicker.Value = Convert.ToDateTime(row["OrderDate"]);

                if (row["CompletionDate"] != DBNull.Value)
                {
                    chkHasCompletionDate.Checked = true;
                    completionDatePicker.Value = Convert.ToDateTime(row["CompletionDate"]);
                }

                cmbStatus.SelectedItem = row["Status"].ToString();
                txtTotalAmount.Text = row["TotalAmount"].ToString();
                txtDescription.Text = row["Description"].ToString();
            }
        }

        private void chkHasCompletionDate_CheckedChanged(object sender, EventArgs e)
        {
            completionDatePicker.Enabled = chkHasCompletionDate.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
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

            decimal totalAmount;
            if (!decimal.TryParse(txtTotalAmount.Text, out totalAmount))
            {
                MessageBox.Show("Сумма должна быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string completionDateValue = chkHasCompletionDate.Checked
                ? $"'{completionDatePicker.Value:yyyy-MM-dd}'"
                : "NULL";

            string query = $@"
                UPDATE Orders SET
                    OrderNumber = '{txtOrderNumber.Text.Replace("'", "''")}',
                    ClientName = '{txtClientName.Text.Replace("'", "''")}',
                    OrderDate = '{orderDatePicker.Value:yyyy-MM-dd}',
                    CompletionDate = {completionDateValue},
                    Status = '{cmbStatus.SelectedItem}',
                    TotalAmount = {totalAmount.ToString().Replace(",", ".")},
                    Description = '{txtDescription.Text.Replace("'", "''")}'
                WHERE Id = {orderId}";

            try
            {
                DatabaseHelper.ExecuteNonQuery(query);
                MessageBox.Show("Заказ успешно обновлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}