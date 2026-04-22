namespace prKol_zad2_Nizov
{
    partial class Form1
    {
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;

        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Text = "Путь к файлу:";

            // textBox1
            this.textBox1.Location = new System.Drawing.Point(12, 35);
            this.textBox1.Size = new System.Drawing.Size(450, 20);

            // button1
            this.button1.Location = new System.Drawing.Point(470, 33);
            this.button1.Size = new System.Drawing.Size(120, 23);
            this.button1.Text = "Обработать файл";
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // label3 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 60);
            this.label3.Text = "Пример: C:\\text.txt";
            this.label3.ForeColor = System.Drawing.Color.Gray;

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 85);
            this.label2.Text = "Результат:";

            // textBox2 
            this.textBox2.Location = new System.Drawing.Point(12, 105);
            this.textBox2.Size = new System.Drawing.Size(580, 300);
            this.textBox2.Multiline = true;
            this.textBox2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox2.ReadOnly = true;

            // Form1
            this.ClientSize = new System.Drawing.Size(610, 430);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Text = "Обработка файла";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
