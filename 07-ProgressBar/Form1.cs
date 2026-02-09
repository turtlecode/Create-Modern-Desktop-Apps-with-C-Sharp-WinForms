namespace _07_ProgressBar;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.Size = new Size(600, 350);

        ProgressBar progress = new ProgressBar();
        progress.Size = new Size(400, 40);
        progress.Location = new Point(100, 100);
        this.Controls.Add(progress);

        Button btn = new Button();
        btn.Text = "Start";
        btn.Size = new Size(150, 60);
        btn.Location = new Point(225, 160);
        btn.Click += (s, e) =>
        {
            progress.Value = 0;
            for (int i = 0; i <= 100; i += 10)
            {
                progress.Value = i;
                System.Threading.Thread.Sleep(200);
                Application.DoEvents();
            }
            MessageBox.Show("Completed!");
        };

        this.Controls.Add(btn);
    }
}
