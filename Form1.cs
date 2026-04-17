using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace variant_3_word
{
    public partial class Form1 : Form
    {
        private Process wordProcess;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Статус: запуск редактора...";
            btnStart.Enabled = false;

            try
            {
                wordProcess = new Process();
                wordProcess.StartInfo.FileName = "winword.exe";
                wordProcess.StartInfo.UseShellExecute = true;

                wordProcess.Start();

                lblStatus.Text = "Статус: редактор запущено. Очікування завершення...";

                await Task.Run(() =>
                {
                    wordProcess.WaitForExit();
                });

                lblStatus.Text = "Статус: редактор закрито";
                MessageBox.Show("Редактор закритий", "Повідомлення",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Статус: помилка запуску";
                MessageBox.Show("Не вдалося запустити Microsoft Word.\n\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnStart.Enabled = true;

                if (wordProcess != null)
                {
                    wordProcess.Close();
                    wordProcess = null;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
            lblStatus.Text = "Статус: очікування запуску";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtLog.AppendText("Індивідуальне завдання. Щеголь. Варіант 3\r\n");
            txtLog.AppendText("Запуск Microsoft Word як дочірнього процесу.\r\n");
            txtLog.AppendText("Після закриття редактора буде показано повідомлення.\r\n\r\n");
        }
    }
}