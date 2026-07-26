namespace MailingCrud;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private Panel topPanel;
    private Button btnConnect;
    private Button btnDisconnect;
    private Label lblStatus;
    private TabControl tabControl1;

    private void InitializeComponent()
    {
        topPanel = new Panel();
        btnConnect = new Button();
        btnDisconnect = new Button();
        lblStatus = new Label();
        tabControl1 = new TabControl();
        SuspendLayout();

        btnConnect.Location = new Point(12, 10);
        btnConnect.Size = new Size(110, 30);
        btnConnect.Text = "Підключитися";
        btnConnect.Click += btnConnect_Click;

        btnDisconnect.Location = new Point(130, 10);
        btnDisconnect.Size = new Size(110, 30);
        btnDisconnect.Text = "Відключитися";
        btnDisconnect.Click += btnDisconnect_Click;

        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(250, 18);
        lblStatus.Text = "Немає з'єднання";

        topPanel.Dock = DockStyle.Top;
        topPanel.Height = 50;
        topPanel.Controls.Add(btnConnect);
        topPanel.Controls.Add(btnDisconnect);
        topPanel.Controls.Add(lblStatus);

        tabControl1.Dock = DockStyle.Fill;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 640);
        Controls.Add(tabControl1);
        Controls.Add(topPanel);
        Text = "Список розсилки товарів. CRUD-операції.";
        ResumeLayout(false);
    }
}
