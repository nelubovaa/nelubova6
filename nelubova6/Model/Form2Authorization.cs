using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using nelubova6.ModelEF;

namespace nelubova6.ModelEF
{
    public partial class Form2Authorization : Form
    {
        private object loginTextBox;
        private object passwordTextBox;

        public Form2Authorization()
        {
            InitializeComponent();
        }

        private void Form2Authorization_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            if (model.UsersHashDBnel.ToList().Any(x =>
            x == loginTextBox &&
            x.Password == SHA256Builder.ConvertToHash((string)passwordTextBox)))
            {
                MessageBox.Show("Пользователь найден");
                return;
            }
            MessageBox.Show("Пользователь не найден");
        }
    }
}
