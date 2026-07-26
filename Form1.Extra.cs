using Dapper;

namespace MailingCrud;

public partial class Form1
{
    private ComboBox cmbExtraCountry = new ComboBox();
    private ComboBox cmbExtraBuyer = new ComboBox();
    private ComboBox cmbExtraCategory = new ComboBox();
    private DataGridView dgvExtraResults = new DataGridView();

    private TabPage BuildExtraTab()
    {
        var page = new TabPage("Додатково");

        var lblCountry = new Label { Text = "Країна:", Location = new Point(12, 15), AutoSize = true };
        cmbExtraCountry.Location = new Point(90, 11);
        cmbExtraCountry.Size = new Size(180, 23);
        cmbExtraCountry.DropDownStyle = ComboBoxStyle.DropDownList;

        var btnCitiesOfCountry = new Button { Text = "Міста цієї країни", Location = new Point(280, 9), Size = new Size(160, 28) };
        btnCitiesOfCountry.Click += async (s, e) => await ShowCitiesOfCountry();

        var lblBuyer = new Label { Text = "Покупець:", Location = new Point(12, 51), AutoSize = true };
        cmbExtraBuyer.Location = new Point(90, 47);
        cmbExtraBuyer.Size = new Size(250, 23);
        cmbExtraBuyer.DropDownStyle = ComboBoxStyle.DropDownList;

        var btnCategoriesOfBuyer = new Button { Text = "Розділи цього покупця", Location = new Point(350, 45), Size = new Size(180, 28) };
        btnCategoriesOfBuyer.Click += async (s, e) => await ShowCategoriesOfBuyer();

        var lblCategory = new Label { Text = "Розділ:", Location = new Point(12, 87), AutoSize = true };
        cmbExtraCategory.Location = new Point(90, 83);
        cmbExtraCategory.Size = new Size(180, 23);
        cmbExtraCategory.DropDownStyle = ComboBoxStyle.DropDownList;

        var btnPromotionsOfCategory = new Button { Text = "Акції цього розділу", Location = new Point(280, 81), Size = new Size(160, 28) };
        btnPromotionsOfCategory.Click += async (s, e) => await ShowPromotionsOfCategory();

        var btnLoadCombos = new Button { Text = "Оновити списки вибору", Location = new Point(12, 119), Size = new Size(180, 28) };
        btnLoadCombos.Click += async (s, e) => await LoadExtraCombos();

        dgvExtraResults.Location = new Point(12, 160);
        dgvExtraResults.Size = new Size(900, 400);
        dgvExtraResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvExtraResults.ReadOnly = true;
        dgvExtraResults.AllowUserToAddRows = false;
        dgvExtraResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        page.Controls.Add(lblCountry);
        page.Controls.Add(cmbExtraCountry);
        page.Controls.Add(btnCitiesOfCountry);
        page.Controls.Add(lblBuyer);
        page.Controls.Add(cmbExtraBuyer);
        page.Controls.Add(btnCategoriesOfBuyer);
        page.Controls.Add(lblCategory);
        page.Controls.Add(cmbExtraCategory);
        page.Controls.Add(btnPromotionsOfCategory);
        page.Controls.Add(btnLoadCombos);
        page.Controls.Add(dgvExtraResults);

        return page;
    }

    private async Task LoadExtraCombos()
    {
        if (!EnsureConnected()) return;
        try
        {
            await LoadCountriesCombo(cmbExtraCountry);
            await LoadCategoriesCombo(cmbExtraCategory);

            var buyers = await connection!.QueryAsync("SELECT Id, FullName FROM Buyers");
            cmbExtraBuyer.Items.Clear();
            foreach (var b in buyers)
            {
                cmbExtraBuyer.Items.Add(new ComboItem { Id = b.Id, Name = b.FullName });
            }
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task ShowCitiesOfCountry()
    {
        if (!EnsureConnected()) return;
        if (cmbExtraCountry.SelectedItem is not ComboItem country)
        {
            MessageBox.Show("Оберіть країну.");
            return;
        }
        try
        {
            var result = (await connection!.QueryAsync<City>("SELECT * FROM Cities WHERE CountryId = @CountryId", new { CountryId = country.Id })).ToList();
            dgvExtraResults.DataSource = result;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task ShowCategoriesOfBuyer()
    {
        if (!EnsureConnected()) return;
        if (cmbExtraBuyer.SelectedItem is not ComboItem buyer)
        {
            MessageBox.Show("Оберіть покупця.");
            return;
        }
        try
        {
            const string sql = @"
                SELECT cat.Id, cat.Name
                FROM BuyerCategories bc
                JOIN Categories cat ON bc.CategoryId = cat.Id
                WHERE bc.BuyerId = @BuyerId";

            var result = (await connection!.QueryAsync<Category>(sql, new { BuyerId = buyer.Id })).ToList();
            dgvExtraResults.DataSource = result;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task ShowPromotionsOfCategory()
    {
        if (!EnsureConnected()) return;
        if (cmbExtraCategory.SelectedItem is not ComboItem category)
        {
            MessageBox.Show("Оберіть розділ.");
            return;
        }
        try
        {
            var result = (await connection!.QueryAsync<Promotion>("SELECT * FROM Promotions WHERE CategoryId = @CategoryId", new { CategoryId = category.Id })).ToList();
            dgvExtraResults.DataSource = result;
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
