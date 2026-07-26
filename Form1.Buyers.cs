using Dapper;

namespace MailingCrud;

public partial class Form1
{
    private DataGridView dgvBuyers = new DataGridView();
    private TextBox txtBuyerName = new TextBox();
    private DateTimePicker dtpBuyerBirth = new DateTimePicker();
    private ComboBox cmbBuyerGender = new ComboBox();
    private TextBox txtBuyerEmail = new TextBox();
    private ComboBox cmbBuyerCountry = new ComboBox();
    private ComboBox cmbBuyerCity = new ComboBox();
    private int? selectedBuyerId;

    private class BuyerRow
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public int CityId { get; set; }
    }

    private TabPage BuildBuyersTab()
    {
        var page = new TabPage("Покупці");

        dgvBuyers.Dock = DockStyle.Top;
        dgvBuyers.Height = 260;
        dgvBuyers.ReadOnly = true;
        dgvBuyers.AllowUserToAddRows = false;
        dgvBuyers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBuyers.SelectionChanged += (s, e) =>
        {
            if (dgvBuyers.CurrentRow?.DataBoundItem is BuyerRow b)
            {
                selectedBuyerId = b.Id;
                txtBuyerName.Text = b.FullName;
                dtpBuyerBirth.Value = b.BirthDate;
                cmbBuyerGender.Text = b.Gender;
                txtBuyerEmail.Text = b.Email;
                SelectComboItem(cmbBuyerCountry, b.CountryId);
                SelectComboItem(cmbBuyerCity, b.CityId);
            }
        };

        var lblName = new Label { Text = "ПІБ:", Location = new Point(12, 272), AutoSize = true };
        txtBuyerName.Location = new Point(60, 268);
        txtBuyerName.Size = new Size(180, 23);

        var lblBirth = new Label { Text = "Дата нар.:", Location = new Point(250, 272), AutoSize = true };
        dtpBuyerBirth.Location = new Point(320, 268);
        dtpBuyerBirth.Size = new Size(120, 23);
        dtpBuyerBirth.Format = DateTimePickerFormat.Short;

        var lblGender = new Label { Text = "Стать:", Location = new Point(455, 272), AutoSize = true };
        cmbBuyerGender.Location = new Point(505, 268);
        cmbBuyerGender.Size = new Size(110, 23);
        cmbBuyerGender.Items.AddRange(new object[] { "Чоловіча", "Жіноча" });

        var lblEmail = new Label { Text = "Email:", Location = new Point(12, 304), AutoSize = true };
        txtBuyerEmail.Location = new Point(60, 300);
        txtBuyerEmail.Size = new Size(220, 23);

        var lblCountry = new Label { Text = "Країна:", Location = new Point(295, 304), AutoSize = true };
        cmbBuyerCountry.Location = new Point(350, 300);
        cmbBuyerCountry.Size = new Size(140, 23);
        cmbBuyerCountry.DropDownStyle = ComboBoxStyle.DropDownList;

        var lblCity = new Label { Text = "Місто:", Location = new Point(500, 304), AutoSize = true };
        cmbBuyerCity.Location = new Point(550, 300);
        cmbBuyerCity.Size = new Size(140, 23);
        cmbBuyerCity.DropDownStyle = ComboBoxStyle.DropDownList;

        var btnRefresh = new Button { Text = "Оновити список", Location = new Point(12, 336), Size = new Size(140, 28) };
        btnRefresh.Click += async (s, e) => await RefreshBuyers();

        var btnInsert = new Button { Text = "Додати", Location = new Point(160, 336), Size = new Size(100, 28) };
        btnInsert.Click += async (s, e) => await InsertBuyer();

        var btnUpdate = new Button { Text = "Оновити", Location = new Point(270, 336), Size = new Size(100, 28) };
        btnUpdate.Click += async (s, e) => await UpdateBuyer();

        var btnDelete = new Button { Text = "Видалити", Location = new Point(380, 336), Size = new Size(100, 28) };
        btnDelete.Click += async (s, e) => await DeleteBuyer();

        page.Controls.Add(dgvBuyers);
        page.Controls.Add(lblName);
        page.Controls.Add(txtBuyerName);
        page.Controls.Add(lblBirth);
        page.Controls.Add(dtpBuyerBirth);
        page.Controls.Add(lblGender);
        page.Controls.Add(cmbBuyerGender);
        page.Controls.Add(lblEmail);
        page.Controls.Add(txtBuyerEmail);
        page.Controls.Add(lblCountry);
        page.Controls.Add(cmbBuyerCountry);
        page.Controls.Add(lblCity);
        page.Controls.Add(cmbBuyerCity);
        page.Controls.Add(btnRefresh);
        page.Controls.Add(btnInsert);
        page.Controls.Add(btnUpdate);
        page.Controls.Add(btnDelete);

        return page;
    }

    private async Task LoadCitiesCombo(ComboBox combo)
    {
        if (!EnsureConnected()) return;
        var cities = await connection!.QueryAsync<City>("SELECT * FROM Cities");
        combo.Items.Clear();
        foreach (var c in cities)
        {
            combo.Items.Add(new ComboItem { Id = c.Id, Name = c.Name });
        }
    }

    private async Task RefreshBuyers()
    {
        if (!EnsureConnected()) return;
        try
        {
            await LoadCountriesCombo(cmbBuyerCountry);
            await LoadCitiesCombo(cmbBuyerCity);

            const string sql = @"
                SELECT b.Id, b.FullName, b.BirthDate, b.Gender, b.Email, c.Name AS City, co.Name AS Country, b.CountryId, b.CityId
                FROM Buyers b
                JOIN Cities c ON b.CityId = c.Id
                JOIN Countries co ON b.CountryId = co.Id";

            var result = (await connection!.QueryAsync<BuyerRow>(sql)).ToList();
            dgvBuyers.DataSource = result;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task InsertBuyer()
    {
        if (!EnsureConnected()) return;
        if (string.IsNullOrWhiteSpace(txtBuyerName.Text) || cmbBuyerCountry.SelectedItem is not ComboItem country || cmbBuyerCity.SelectedItem is not ComboItem city)
        {
            MessageBox.Show("Заповніть ПІБ, оберіть країну та місто.");
            return;
        }
        try
        {
            const string sql = @"
                INSERT INTO Buyers (FullName, BirthDate, Gender, Email, CountryId, CityId)
                VALUES (@FullName, @BirthDate, @Gender, @Email, @CountryId, @CityId)";

            await connection!.ExecuteAsync(sql, new
            {
                FullName = txtBuyerName.Text,
                BirthDate = dtpBuyerBirth.Value.Date,
                Gender = cmbBuyerGender.Text,
                Email = txtBuyerEmail.Text,
                CountryId = country.Id,
                CityId = city.Id
            });
            await RefreshBuyers();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task UpdateBuyer()
    {
        if (!EnsureConnected()) return;
        if (selectedBuyerId is null || cmbBuyerCountry.SelectedItem is not ComboItem country || cmbBuyerCity.SelectedItem is not ComboItem city)
        {
            MessageBox.Show("Оберіть покупця у таблиці, країну та місто.");
            return;
        }
        try
        {
            const string sql = @"
                UPDATE Buyers
                SET FullName=@FullName, BirthDate=@BirthDate, Gender=@Gender, Email=@Email, CountryId=@CountryId, CityId=@CityId
                WHERE Id=@Id";

            await connection!.ExecuteAsync(sql, new
            {
                FullName = txtBuyerName.Text,
                BirthDate = dtpBuyerBirth.Value.Date,
                Gender = cmbBuyerGender.Text,
                Email = txtBuyerEmail.Text,
                CountryId = country.Id,
                CityId = city.Id,
                Id = selectedBuyerId
            });
            await RefreshBuyers();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task DeleteBuyer()
    {
        if (!EnsureConnected()) return;
        if (selectedBuyerId is null)
        {
            MessageBox.Show("Оберіть покупця у таблиці.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("DELETE FROM BuyerCategories WHERE BuyerId = @Id", new { Id = selectedBuyerId });
            await connection!.ExecuteAsync("DELETE FROM Buyers WHERE Id = @Id", new { Id = selectedBuyerId });
            selectedBuyerId = null;
            txtBuyerName.Clear();
            txtBuyerEmail.Clear();
            await RefreshBuyers();
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
