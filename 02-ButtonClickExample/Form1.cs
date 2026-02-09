namespace _02_ButtonClickExample;

public partial class Form1 : Form
{
        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(500, 300);

            Button btnBig = new Button();
            btnBig.Text = "BIG BUTTON";
            btnBig.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnBig.Size = new Size(250, 100);
            btnBig.Location = new Point(120, 80);
            btnBig.Click += BtnClick_Click;

            this.Controls.Add(btnBig);
        }

        private void BtnClick_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Button was clicked!");
        }
}
