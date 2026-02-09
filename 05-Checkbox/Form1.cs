namespace _05_Checkbox;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.Size = new Size(500, 350);

        CheckBox chk = new CheckBox();
        chk.Text = "I agree to terms";
        chk.Size = new Size(150, 50);
        chk.Font = new Font("Segoe UI", 12);
        chk.Location = new Point(150, 100);
        this.Controls.Add(chk);

        Button btn = new Button();
        btn.Text = "Continue";
        btn.Size = new Size(150, 60);
        btn.Location = new Point(170, 160);
        btn.Click += (s, e) =>
        {
            if (chk.Checked)
                MessageBox.Show("Accepted!");
            else
                MessageBox.Show("Please agree first.");
        };
        this.Controls.Add(btn);
    }
}
