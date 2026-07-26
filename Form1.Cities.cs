using Dapper;

namespace MailingCrud;

public partial class Form1
{
    private DataGridView dgvCities = new DataGridView();
    private TextBox txtCityName = new TextBox();
    private ComboBox cmbCityCountry = new ComboBox();
    private int? selectedCityId;

    private TabPage BuildCitiesTab()
    {
        var page = new TabPage("Міста");

        dgvCities.Dock = DockStyle.Top;
        dgvCities.Height = 300;
        dgvCities.ReadOnly = true;
        dgvCities.AllowUserToAddRows = false;
        dgvCities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCities.SelectionChanged += (s, e) =>
        {
            if (dgvCities.CurrentRow?.DataBoundItem is City c)
            {
                selectedCityId = c.Id;
                txtCityName.Text = c.Name;
                SelectComboItem(cmbCityCountry, c.CountryId);
            }
        };

        var lblName = new Label { Text = "Назва:", Location = new Point(12, 312), AutoSize = true };
        txtCityName.Location = new Point(80, 308);
        txtCityName.Size = new Size(160, 23);

        var lblCountry = new Label { Text = "Країна:", Location = new Point(250, 312), AutoSize = true };
        cmbCityCountry.Location = new Point(310, 308);
        cmbCityCountry.Size = new Size(150, 23);
        cmbCityCountry.DropDownStyle = ComboBoxStyle.DropDownList;

        var btnRefresh = new Button { Text = "Оновити список", Location = new Point(12, 344), Size = new Size(140, 28) };
        btnRefresh.Click += async (s, e) => await RefreshCities();

        var btnInsert = new Button { Text = "Додати", Location = new Point(160, 344), Size = new Size(100, 28) };
        btnInsert.Click += async (s, e) => await InsertCity();

        var btnUpdate = new Button { Text = "Оновити", Location = new Point(270, 344), Size = new Size(100, 28) };
        btnUpdate.Click += async (s, e) => await UpdateCity();

        var btnDelete = new Button { Text = "Видалити", Location = new Point(380, 344), Size = new Size(100, 28) };
        btnDelete.Click += async (s, e) => await DeleteCity();

        page.Controls.Add(dgvCities);
        page.Controls.Add(lblName);
        page.Controls.Add(txtCityName);
        page.Controls.Add(lblCountry);
        page.Controls.Add(cmbCityCountry);
        page.Controls.Add(btnRefresh);
        page.Controls.Add(btnInsert);
        page.Controls.Add(btnUpdate);
        page.Controls.Add(btnDelete);

        return page;
    }

    private static void SelectComboItem(ComboBox combo, int id)
    {
        foreach (var item in combo.Items)
        {
            if (item is ComboItem ci && ci.Id == id)
            {
                combo.SelectedItem = ci;
                return;
            }
        }
    }

    private async Task LoadCountriesCombo(ComboBox combo)
    {
        if (!EnsureConnected()) return;
        var countries = await connection!.QueryAsync<Country>("SELECT * FROM Countries");
        combo.Items.Clear();
        foreach (var c in countries)
        {
            combo.Items.Add(new ComboItem { Id = c.Id, Name = c.Name });
        }
    }

    private async Task RefreshCities()
    {
        if (!EnsureConnected()) return;
        try
        {
            await LoadCountriesCombo(cmbCityCountry);
            var result = (await connection!.QueryAsync<City>("SELECT * FROM Cities")).ToList();
            dgvCities.DataSource = result;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task InsertCity()
    {
        if (!EnsureConnected()) return;
        if (string.IsNullOrWhiteSpace(txtCityName.Text) || cmbCityCountry.SelectedItem is not ComboItem country)
        {
            MessageBox.Show("Введіть назву міста та оберіть країну.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("INSERT INTO Cities (Name, CountryId) VALUES (@Name, @CountryId)",
                new { Name = txtCityName.Text, CountryId = country.Id });
            await RefreshCities();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task UpdateCity()
    {
        if (!EnsureConnected()) return;
        if (selectedCityId is null || cmbCityCountry.SelectedItem is not ComboItem country)
        {
            MessageBox.Show("Оберіть місто у таблиці та країну.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("UPDATE Cities SET Name = @Name, CountryId = @CountryId WHERE Id = @Id",
                new { Name = txtCityName.Text, CountryId = country.Id, Id = selectedCityId });
            await RefreshCities();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task DeleteCity()
    {
        if (!EnsureConnected()) return;
        if (selectedCityId is null)
        {
            MessageBox.Show("Оберіть місто у таблиці.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("DELETE FROM Cities WHERE Id = @Id", new { Id = selectedCityId });
            selectedCityId = null;
            txtCityName.Clear();
            await RefreshCities();
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
