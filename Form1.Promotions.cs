using Dapper;

namespace MailingCrud;

public partial class Form1
{
    private DataGridView dgvPromotions = new DataGridView();
    private TextBox txtPromoName = new TextBox();
    private ComboBox cmbPromoCategory = new ComboBox();
    private ComboBox cmbPromoCountry = new ComboBox();
    private DateTimePicker dtpPromoStart = new DateTimePicker();
    private DateTimePicker dtpPromoEnd = new DateTimePicker();
    private int? selectedPromoId;

    private class PromotionRow
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CategoryId { get; set; }
        public int CountryId { get; set; }
    }

    private TabPage BuildPromotionsTab()
    {
        var page = new TabPage("Акційні товари");

        dgvPromotions.Dock = DockStyle.Top;
        dgvPromotions.Height = 260;
        dgvPromotions.ReadOnly = true;
        dgvPromotions.AllowUserToAddRows = false;
        dgvPromotions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPromotions.SelectionChanged += (s, e) =>
        {
            if (dgvPromotions.CurrentRow?.DataBoundItem is PromotionRow p)
            {
                selectedPromoId = p.Id;
                txtPromoName.Text = p.ProductName;
                dtpPromoStart.Value = p.StartDate;
                dtpPromoEnd.Value = p.EndDate;
                SelectComboItem(cmbPromoCategory, p.CategoryId);
                SelectComboItem(cmbPromoCountry, p.CountryId);
            }
        };

        var lblName = new Label { Text = "Товар:", Location = new Point(12, 272), AutoSize = true };
        txtPromoName.Location = new Point(70, 268);
        txtPromoName.Size = new Size(200, 23);

        var lblCategory = new Label { Text = "Розділ:", Location = new Point(290, 272), AutoSize = true };
        cmbPromoCategory.Location = new Point(345, 268);
        cmbPromoCategory.Size = new Size(140, 23);
        cmbPromoCategory.DropDownStyle = ComboBoxStyle.DropDownList;

        var lblCountry = new Label { Text = "Країна:", Location = new Point(500, 272), AutoSize = true };
        cmbPromoCountry.Location = new Point(555, 268);
        cmbPromoCountry.Size = new Size(140, 23);
        cmbPromoCountry.DropDownStyle = ComboBoxStyle.DropDownList;

        var lblStart = new Label { Text = "Початок:", Location = new Point(12, 304), AutoSize = true };
        dtpPromoStart.Location = new Point(70, 300);
        dtpPromoStart.Size = new Size(120, 23);
        dtpPromoStart.Format = DateTimePickerFormat.Short;

        var lblEnd = new Label { Text = "Кінець:", Location = new Point(210, 304), AutoSize = true };
        dtpPromoEnd.Location = new Point(265, 300);
        dtpPromoEnd.Size = new Size(120, 23);
        dtpPromoEnd.Format = DateTimePickerFormat.Short;

        var btnRefresh = new Button { Text = "Оновити список", Location = new Point(12, 336), Size = new Size(140, 28) };
        btnRefresh.Click += async (s, e) => await RefreshPromotions();

        var btnInsert = new Button { Text = "Додати", Location = new Point(160, 336), Size = new Size(100, 28) };
        btnInsert.Click += async (s, e) => await InsertPromotion();

        var btnUpdate = new Button { Text = "Оновити", Location = new Point(270, 336), Size = new Size(100, 28) };
        btnUpdate.Click += async (s, e) => await UpdatePromotion();

        var btnDelete = new Button { Text = "Видалити", Location = new Point(380, 336), Size = new Size(100, 28) };
        btnDelete.Click += async (s, e) => await DeletePromotion();

        page.Controls.Add(dgvPromotions);
        page.Controls.Add(lblName);
        page.Controls.Add(txtPromoName);
        page.Controls.Add(lblCategory);
        page.Controls.Add(cmbPromoCategory);
        page.Controls.Add(lblCountry);
        page.Controls.Add(cmbPromoCountry);
        page.Controls.Add(lblStart);
        page.Controls.Add(dtpPromoStart);
        page.Controls.Add(lblEnd);
        page.Controls.Add(dtpPromoEnd);
        page.Controls.Add(btnRefresh);
        page.Controls.Add(btnInsert);
        page.Controls.Add(btnUpdate);
        page.Controls.Add(btnDelete);

        return page;
    }

    private async Task LoadCategoriesCombo(ComboBox combo)
    {
        if (!EnsureConnected()) return;
        var categories = await connection!.QueryAsync<Category>("SELECT * FROM Categories");
        combo.Items.Clear();
        foreach (var c in categories)
        {
            combo.Items.Add(new ComboItem { Id = c.Id, Name = c.Name });
        }
    }

    private async Task RefreshPromotions()
    {
        if (!EnsureConnected()) return;
        try
        {
            await LoadCategoriesCombo(cmbPromoCategory);
            await LoadCountriesCombo(cmbPromoCountry);

            const string sql = @"
                SELECT p.Id, p.ProductName, cat.Name AS Category, co.Name AS Country, p.StartDate, p.EndDate, p.CategoryId, p.CountryId
                FROM Promotions p
                JOIN Categories cat ON p.CategoryId = cat.Id
                JOIN Countries co ON p.CountryId = co.Id";

            var result = (await connection!.QueryAsync<PromotionRow>(sql)).ToList();
            dgvPromotions.DataSource = result;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task InsertPromotion()
    {
        if (!EnsureConnected()) return;
        if (string.IsNullOrWhiteSpace(txtPromoName.Text) || cmbPromoCategory.SelectedItem is not ComboItem category || cmbPromoCountry.SelectedItem is not ComboItem country)
        {
            MessageBox.Show("Заповніть назву товару, оберіть розділ та країну.");
            return;
        }
        try
        {
            const string sql = @"
                INSERT INTO Promotions (ProductName, CategoryId, CountryId, StartDate, EndDate)
                VALUES (@ProductName, @CategoryId, @CountryId, @StartDate, @EndDate)";

            await connection!.ExecuteAsync(sql, new
            {
                ProductName = txtPromoName.Text,
                CategoryId = category.Id,
                CountryId = country.Id,
                StartDate = dtpPromoStart.Value.Date,
                EndDate = dtpPromoEnd.Value.Date
            });
            await RefreshPromotions();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task UpdatePromotion()
    {
        if (!EnsureConnected()) return;
        if (selectedPromoId is null || cmbPromoCategory.SelectedItem is not ComboItem category || cmbPromoCountry.SelectedItem is not ComboItem country)
        {
            MessageBox.Show("Оберіть акцію у таблиці, розділ та країну.");
            return;
        }
        try
        {
            const string sql = @"
                UPDATE Promotions
                SET ProductName=@ProductName, CategoryId=@CategoryId, CountryId=@CountryId, StartDate=@StartDate, EndDate=@EndDate
                WHERE Id=@Id";

            await connection!.ExecuteAsync(sql, new
            {
                ProductName = txtPromoName.Text,
                CategoryId = category.Id,
                CountryId = country.Id,
                StartDate = dtpPromoStart.Value.Date,
                EndDate = dtpPromoEnd.Value.Date,
                Id = selectedPromoId
            });
            await RefreshPromotions();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task DeletePromotion()
    {
        if (!EnsureConnected()) return;
        if (selectedPromoId is null)
        {
            MessageBox.Show("Оберіть акцію у таблиці.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("DELETE FROM Promotions WHERE Id = @Id", new { Id = selectedPromoId });
            selectedPromoId = null;
            txtPromoName.Clear();
            await RefreshPromotions();
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
