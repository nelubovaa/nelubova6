using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using nelubova6.ModelEF;

namespace nelubova6
{
    public partial class Form1AddUsers : Form
    {
        public Form1AddUsers()
        {
            InitializeComponent();
        }

        ModelEF.ModelEF model = new ModelEF.ModelEF();
        void StartLoad ()
        {
            dataGridView1.DataSource = model.UsersHashDBnel.ToList();
        }
        private void Form1AddUsers_Load(object sender, EventArgs e)
        {
            StartLoad();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (loginTextBox.Text == "" ||
                passwordTextBox.Text == "" ||
                firstNameTextBox.Text == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            UsersHashDBnel usersHashDBnel = new UsersHashDBnel();
            usersHashDBnel.Login = loginTextBox.Text;
            usersHashDBnel.Password = SHA256Builder.ConvertToHash(passwordTextBox.Text);
            usersHashDBnel.FirstName = firstNameTextBox.Text;
            try
            {
                model.UsersHashDBnel.Add(usersHashDBnel);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            { 
                StartLoad() ;
            }
            loginTextBox.Text = "";
            passwordTextBox.Text = "";
            firstNameTextBox.Text = "";
            MessageBox.Show("Данные добавлены");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2Authorization form2 = new Form2Authorization();
            form2.ShowDialog();
        }

       
        
    }
}
