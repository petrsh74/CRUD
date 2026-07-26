using Dapper;

namespace MailingCrud;

public partial class Form1
{
    private DataGridView dgvCategories = new DataGridView();
    private TextBox txtCategoryName = new TextBox();
    private int? selectedCategoryId;

    private TabPage BuildCategoriesTab()
    {
        var page = new TabPage("Розділи");

        dgvCategories.Dock = DockStyle.Top;
        dgvCategories.Height = 300;
        dgvCategories.ReadOnly = true;
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.SelectionChanged += (s, e) =>
        {
            if (dgvCategories.CurrentRow?.DataBoundItem is Category c)
            {
                selectedCategoryId = c.Id;
                txtCategoryName.Text = c.Name;
            }
        };

        var lblName = new Label { Text = "Назва:", Location = new Point(12, 312), AutoSize = true };
        txtCategoryName.Location = new Point(80, 308);
        txtCategoryName.Size = new Size(200, 23);

        var btnRefresh = new Button { Text = "Оновити список", Location = new Point(300, 306), Size = new Size(140, 28) };
        btnRefresh.Click += async (s, e) => await RefreshCategories();

        var btnInsert = new Button { Text = "Додати", Location = new Point(450, 306), Size = new Size(100, 28) };
        btnInsert.Click += async (s, e) => await InsertCategory();

        var btnUpdate = new Button { Text = "Оновити", Location = new Point(560, 306), Size = new Size(100, 28) };
        btnUpdate.Click += async (s, e) => await UpdateCategory();

        var btnDelete = new Button { Text = "Видалити", Location = new Point(670, 306), Size = new Size(100, 28) };
        btnDelete.Click += async (s, e) => await DeleteCategory();

        page.Controls.Add(dgvCategories);
        page.Controls.Add(lblName);
        page.Controls.Add(txtCategoryName);
        page.Controls.Add(btnRefresh);
        page.Controls.Add(btnInsert);
        page.Controls.Add(btnUpdate);
        page.Controls.Add(btnDelete);

        return page;
    }

    private async Task RefreshCategories()
    {
        if (!EnsureConnected()) return;
        try
        {
            var result = (await connection!.QueryAsync<Category>("SELECT * FROM Categories")).ToList();
            dgvCategories.DataSource = result;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task InsertCategory()
    {
        if (!EnsureConnected()) return;
        if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
        {
            MessageBox.Show("Введіть назву розділу.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("INSERT INTO Categories (Name) VALUES (@Name)", new { Name = txtCategoryName.Text });
            await RefreshCategories();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task UpdateCategory()
    {
        if (!EnsureConnected()) return;
        if (selectedCategoryId is null)
        {
            MessageBox.Show("Оберіть розділ у таблиці.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("UPDATE Categories SET Name = @Name WHERE Id = @Id", new { Name = txtCategoryName.Text, Id = selectedCategoryId });
            await RefreshCategories();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task DeleteCategory()
    {
        if (!EnsureConnected()) return;
        if (selectedCategoryId is null)
        {
            MessageBox.Show("Оберіть розділ у таблиці.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("DELETE FROM Categories WHERE Id = @Id", new { Id = selectedCategoryId });
            selectedCategoryId = null;
            txtCategoryName.Clear();
            await RefreshCategories();
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
