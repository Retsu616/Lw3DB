using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lw3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        
        }

        private void LoadData()
        {
            MySqlConnection connection = DBUtils.GetDBConnection();
            try
            {
                string sqlQuery = @"
                    SELECT 
                        a.abonent_id AS 'ID', 
                        a.full_name AS 'ПІБ Абонента', 
                        a.phone_number AS 'Номер телефону', 
                        t.category_name AS 'Тариф', 
                        t.payment_amount AS 'Вартість тарифу',
                        p.payment_date AS 'Дата оплати',
                        (IFNULL(p.city_payment, 0) + IFNULL(p.intercity_payment, 0) + IFNULL(p.international_payment, 0)) AS 'Загальна сума платежу'
                    FROM abonents a
                    LEFT JOIN tariffs t ON a.tariff_id = t.tariff_id
                    LEFT JOIN payments p ON a.abonent_id = p.abonent_id;";

                MySqlCommand cmd = new MySqlCommand(sqlQuery, connection);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;

                dataGridView1.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["ID"].Width = 45;
                dataGridView1.Columns["Вартість тарифу"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["Вартість тарифу"].Width = 110;
                dataGridView1.Columns["Дата оплати"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["Дата оплати"].Width = 110;
                dataGridView1.Columns["Загальна сума платежу"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["Загальна сума платежу"].Width = 130;
                dataGridView1.Columns["Тариф"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["Тариф"].Width = 200;
                dataGridView1.Columns["Номер телефону"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["Номер телефону"].Width = 200;
                dataGridView1.Columns["ПІБ Абонента"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dataGridView1.Columns["ПІБ Абонента"].Width = 300;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
            MessageBox.Show("Дані успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtPIB_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTariffID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPIB.Text) || string.IsNullOrEmpty(txtPhone.Text) || string.IsNullOrEmpty(txtTariffID.Text))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля для додавання!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MySqlConnection connection = DBUtils.GetDBConnection();
            try
            {
                connection.Open();

                string sqlInsert = "INSERT INTO abonents (full_name, phone_number, tariff_id) VALUES (@name, @phone, @tariffId);";

                MySqlCommand cmd = new MySqlCommand(sqlInsert, connection);
                cmd.Parameters.AddWithValue("@name", txtPIB.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@tariffId", Convert.ToInt32(txtTariffID.Text));

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Нового абонента успішно додано до база!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPIB.Clear();
                    txtPhone.Clear();
                    txtTariffID.Clear();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка додавання: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Будь ласка, виділіть весь рядок з абонентом у таблиці!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int abonentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);
            string abonentName = dataGridView1.SelectedRows[0].Cells["ПІБ Абонента"].Value.ToString();

            DialogResult dialogResult = MessageBox.Show($"Ви дійсно хочете видалити абонента {abonentName} (ID: {abonentId})?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                MySqlConnection connection = DBUtils.GetDBConnection();
                try
                {
                    connection.Open();

                    string deletePayments = "DELETE FROM payments WHERE abonent_id = @id;";
                    MySqlCommand cmdPay = new MySqlCommand(deletePayments, connection);
                    cmdPay.Parameters.AddWithValue("@id", abonentId);
                    cmdPay.ExecuteNonQuery();

                    string deleteAbonent = "DELETE FROM abonents WHERE abonent_id = @id;";
                    MySqlCommand cmdAb = new MySqlCommand(deleteAbonent, connection);
                    cmdAb.Parameters.AddWithValue("@id", abonentId);
                    cmdAb.ExecuteNonQuery();

                    MessageBox.Show("Абонента та його платежі успішно видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка видалення: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

    }
}
