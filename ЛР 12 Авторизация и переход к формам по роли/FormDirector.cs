using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ЛР_12_Авторизация_и_переход_к_формам_по_роли.NewFolder1;

namespace ЛР_12_Авторизация_и_переход_к_формам_по_роли
{
    public partial class FormDirector : Form
    {
        public FormDirector()
        {
            InitializeComponent();
        }

        private void FormDirector_Load(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            label2.Text = FormAuthorization.Enter_User.First_Name + " " + FormAuthorization.Enter_User.Second_Name;
            label3.Text = model.Roles.First(x => x.ID == FormAuthorization.Enter_User.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + FormAuthorization.Enter_User.Pictures);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
