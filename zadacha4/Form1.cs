namespace zadacha4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] arr = new int[5];

            for (int i = 0; i < 5; i++)
            {
                arr[i] = int.Parse(textBox1.Lines[i]);
            }

            for (int i = 0; i < arr.Length / 2; i++)
            {
                int temp = arr[i];
                arr[i] = arr[arr.Length - 1 - i];
                arr[arr.Length - 1 - i] = temp;
            }

            label1.Text =
                "Массив после разворота:\n" +
                string.Join(", ", arr);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
