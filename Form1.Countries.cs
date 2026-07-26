using Dapper;

namespace MailingCrud;

public partial class Form1
{
    private DataGridView dgvCountries = new DataGridView();
    private TextBox txtCountryName = new TextBox();
    private int? selectedCountryId;

    private TabPage BuildCountriesTab()
    {
        var page = new TabPage("Країни");

        dgvCountries.Dock = DockStyle.Top;
        dgvCountries.Height = 300;
        dgvCountries.ReadOnly = true;
        dgvCountries.AllowUserToAddRows = false;
        dgvCountries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCountries.SelectionChanged += (s, e) =>
        {
            if (dgvCountries.CurrentRow?.DataBoundItem is Country c)
            {
                selectedCountryId = c.Id;
                txtCountryName.Text = c.Name;
            }
        };

        var lblName = new Label { Text = "Назва:", Location = new Point(12, 312), AutoSize = true };
        txtCountryName.Location = new Point(80, 308);
        txtCountryName.Size = new Size(200, 23);

        var btnRefresh = new Button { Text = "Оновити список", Location = new Point(300, 306), Size = new Size(140, 28) };
        btnRefresh.Click += async (s, e) => await RefreshCountries();

        var btnInsert = new Button { Text = "Додати", Location = new Point(450, 306), Size = new Size(100, 28) };
        btnInsert.Click += async (s, e) => await InsertCountry();

        var btnUpdate = new Button { Text = "Оновити", Location = new Point(560, 306), Size = new Size(100, 28) };
        btnUpdate.Click += async (s, e) => await UpdateCountry();

        var btnDelete = new Button { Text = "Видалити", Location = new Point(670, 306), Size = new Size(100, 28) };
        btnDelete.Click += async (s, e) => await DeleteCountry();

        page.Controls.Add(dgvCountries);
        page.Controls.Add(lblName);
        page.Controls.Add(txtCountryName);
        page.Controls.Add(btnRefresh);
        page.Controls.Add(btnInsert);
        page.Controls.Add(btnUpdate);
        page.Controls.Add(btnDelete);

        return page;
    }

    private async Task RefreshCountries()
    {
        if (!EnsureConnected()) return;
        try
        {
            var result = (await connection!.QueryAsync<Country>("SELECT * FROM Countries")).ToList();
            dgvCountries.DataSource = result;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task InsertCountry()
    {
        if (!EnsureConnected()) return;
        if (string.IsNullOrWhiteSpace(txtCountryName.Text))
        {
            MessageBox.Show("Введіть назву країни.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("INSERT INTO Countries (Name) VALUES (@Name)", new { Name = txtCountryName.Text });
            await RefreshCountries();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task UpdateCountry()
    {
        if (!EnsureConnected()) return;
        if (selectedCountryId is null)
        {
            MessageBox.Show("Оберіть країну у таблиці.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("UPDATE Countries SET Name = @Name WHERE Id = @Id", new { Name = txtCountryName.Text, Id = selectedCountryId });
            await RefreshCountries();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task DeleteCountry()
    {
        if (!EnsureConnected()) return;
        if (selectedCountryId is null)
        {
            MessageBox.Show("Оберіть країну у таблиці.");
            return;
        }
        try
        {
            await connection!.ExecuteAsync("DELETE FROM Countries WHERE Id = @Id", new { Id = selectedCountryId });
            selectedCountryId = null;
            txtCountryName.Clear();
            await RefreshCountries();
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
