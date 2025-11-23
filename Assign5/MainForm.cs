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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void personBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.personBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.phoneBookDBDataSet);

        }

        private void personBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.personBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.phoneBookDBDataSet);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.personTableAdapter.Fill(this.phoneBookDBDataSet.Person);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void saveButton_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.personBindingSource.EndEdit();
            this.personTableAdapter.Update(this.phoneBookDBDataSet.Person);
        }
        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (personDataGridView.CurrentRow != null)
            {
                personBindingSource.RemoveCurrent();
                this.Validate();
                this.personBindingSource.EndEdit();
                this.personTableAdapter.Update(this.phoneBookDBDataSet.Person);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddPersonForm())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    var newRow = phoneBookDBDataSet.Person.NewPersonRow();
                    newRow.Name = dlg.PersonName;
                    newRow.Phone = dlg.PersonPhone;

                    phoneBookDBDataSet.Person.AddPersonRow(newRow);

                    this.Validate();
                    this.personBindingSource.EndEdit();
                    this.personTableAdapter.Update(this.phoneBookDBDataSet.Person);
                }
            }
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
