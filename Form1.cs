using Microsoft.Data.SqlClient;

namespace MailingCrud;

public partial class Form1 : Form
{
    private const string ConnectionString =
        @"Server=DESKTOP-VNHQ7TP\SQLEXPRESS;Database=MailingListDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True;";

    private SqlConnection? connection;

    public Form1()
    {
        InitializeComponent();

        tabControl1.TabPages.Add(BuildBuyersTab());
        tabControl1.TabPages.Add(BuildCountriesTab());
        tabControl1.TabPages.Add(BuildCitiesTab());
        tabControl1.TabPages.Add(BuildCategoriesTab());
        tabControl1.TabPages.Add(BuildPromotionsTab());
        tabControl1.TabPages.Add(BuildExtraTab());
    }

    private void btnConnect_Click(object? sender, EventArgs e)
    {
        try
        {
            connection = new SqlConnection(ConnectionString);
            connection.Open();
            lblStatus.Text = "З'єднання встановлено";
            MessageBox.Show("Підключення до бази даних успішне.", "Список розсилки", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            connection = null;
            lblStatus.Text = "Немає з'єднання";
            MessageBox.Show($"Не вдалося підключитися до бази даних:\n{ex.Message}", "Список розсилки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDisconnect_Click(object? sender, EventArgs e)
    {
        if (connection != null)
        {
            connection.Close();
            connection.Dispose();
            connection = null;
            lblStatus.Text = "Немає з'єднання";
            MessageBox.Show("Відключення від бази даних виконано.", "Список розсилки", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show("З'єднання з базою даних не встановлено.", "Список розсилки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private bool EnsureConnected()
    {
        if (connection == null || connection.State != System.Data.ConnectionState.Open)
        {
            MessageBox.Show("Спочатку підключіться до бази даних.", "Список розсилки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private static void ShowError(Exception ex)
    {
        MessageBox.Show($"Помилка: {ex.Message}", "Список розсилки", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
