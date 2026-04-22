using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace prKol_zad2_Nizov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string filePath = textBox1.Text;

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл не найден! Укажите правильный путь.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            string result = "";

            for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
            {
                string line = lines[lineIndex];
                string[] words = line.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '\t' },
                                           StringSplitOptions.RemoveEmptyEntries);

                Queue<string> queueBig = new Queue<string>();
                Queue<string> queueSmall = new Queue<string>();

                for (int i = 0; i < words.Length; i++)
                {
                    string word = words[i];

                    if (word.Length > 0)
                    {
                        if (word[0] >= 'А' && word[0] <= 'Я')
                        {
                            queueBig.Enqueue(word);
                        }
                        else if (word[0] >= 'A' && word[0] <= 'Z')
                        {
                            queueBig.Enqueue(word);
                        }
                        else
                        {
                            queueSmall.Enqueue(word);
                        }
                    }
                }

                string lineResult = "";

                while (queueBig.Count > 0)
                {
                    lineResult += queueBig.Dequeue() + " ";
                }

                while (queueSmall.Count > 0)
                {
                    lineResult += queueSmall.Dequeue() + " ";
                }

                if (lineResult.Trim().Length > 0)
                {
                    result += lineResult.Trim() + Environment.NewLine;
                }
            }

            textBox2.Text = result.Trim();
        }
    }
}
