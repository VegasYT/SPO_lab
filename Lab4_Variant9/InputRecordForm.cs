using System;
using System.Windows.Forms;

namespace Lab4_Variant9
{
    public partial class InputRecordForm : Form
    {
        public string Login { get; private set; }
        public string Password { get; private set; }
        public string Email { get; private set; }

        public InputRecordForm()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLogin.Text) ||
                string.IsNullOrWhiteSpace(textBoxPassword.Text) ||
                string.IsNullOrWhiteSpace(textBoxEmail.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            Login = textBoxLogin.Text;
            Password = textBoxPassword.Text;
            Email = textBoxEmail.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}