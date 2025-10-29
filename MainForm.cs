namespace Hanoi
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnSolve_Click(object sender, EventArgs e)
        {
            Hanoi hanoi = new Hanoi(10);
            tb1.Text = hanoi.ToString();

            hanoi.StartSolving();

            tb2.Text = hanoi.ToString();

        }
    }
}
