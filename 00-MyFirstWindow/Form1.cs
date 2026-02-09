namespace _00_MyFirstWindow;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.Text = "My First Window";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Size = new Size(500, 300);
        this.BackColor = Color.LightBlue;
    }
}
