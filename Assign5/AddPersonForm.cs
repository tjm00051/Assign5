using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assign5
{
    public partial class AddPersonForm : Form
    {
        public string PersonName
        {
            get { return txtName.Text; }
            set { txtName.Text = value; }
        }

        public string PersonPhone
        {
            get { return txtPhone.Text; }
            set { txtPhone.Text = value; }
        }

        public AddPersonForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            PersonName = txtName.Text;
            PersonPhone = txtPhone.Text;
        }
    }
}
