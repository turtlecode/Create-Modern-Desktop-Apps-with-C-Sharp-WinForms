namespace _06_Combobox;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.Size = new Size(500, 350);

        ComboBox cmb = new ComboBox();
        cmb.Font = new Font("Segoe UI", 12);
        cmb.Size = new Size(200, 40);
        cmb.Location = new Point(150, 80);
        cmb.Items.Add("Turkey");
        cmb.Items.Add("USA");
        cmb.Items.Add("Germany");
        this.Controls.Add(cmb);

        Button btn = new Button();
        btn.Text = "Select";
        btn.Size = new Size(150, 60);
        btn.Location = new Point(175, 150);
        btn.Click += (s, e) =>
        {
            MessageBox.Show("You chose: " + cmb.SelectedItem);
        };

        this.Controls.Add(btn);
    }

}
