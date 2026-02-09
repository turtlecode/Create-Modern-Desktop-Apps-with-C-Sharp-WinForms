namespace _03_LabelTextInput;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.Size = new Size(600, 400);

        Label lbl = new Label();
        lbl.Text = "Enter your name:";
        lbl.Font = new Font("Segoe UI", 14);
        lbl.Size = new Size(200, 40);
        lbl.Location = new Point(200, 80);
        this.Controls.Add(lbl);

        TextBox txtName = new TextBox();
        txtName.Font = new Font("Segoe UI", 14);
        txtName.Size = new Size(200, 40);
        txtName.Location = new Point(200, 120);
        this.Controls.Add(txtName);

        Button btnShow = new Button();
        btnShow.Text = "Show";
        btnShow.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        btnShow.Size = new Size(150, 60);
        btnShow.Location = new Point(225, 180);
        btnShow.Click += (s, e) =>
        {
            MessageBox.Show("Hello " + txtName.Text);
        };

        this.Controls.Add(btnShow);
    }
}
