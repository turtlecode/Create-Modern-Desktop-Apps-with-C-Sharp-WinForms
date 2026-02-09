namespace _04_RadioButton;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.Size = new Size(500, 350);

        Label lbl = new Label();
        lbl.Text = "Choose your gender:";
        lbl.Size = new Size(200, 40);
        lbl.Font = new Font("Segoe UI", 14);
        lbl.Location = new Point(150, 50);
        this.Controls.Add(lbl);

        RadioButton rbMale = new RadioButton();
        rbMale.Text = "Male";
        rbMale.Font = new Font("Segoe UI", 12);
        rbMale.Location = new Point(180, 100);
        this.Controls.Add(rbMale);

        RadioButton rbFemale = new RadioButton();
        rbFemale.Text = "Female";
        rbFemale.Font = new Font("Segoe UI", 12);
        rbFemale.Location = new Point(180, 140);
        this.Controls.Add(rbFemale);

        Button btn = new Button();
        btn.Text = "Submit";
        btn.Size = new Size(150, 60);
        btn.Location = new Point(170, 200);
        btn.Click += (s, e) =>
        {
            string choice = rbMale.Checked ? "Male" : "Female";
            MessageBox.Show("You selected: " + choice);
        };
        this.Controls.Add(btn);
    }

}
