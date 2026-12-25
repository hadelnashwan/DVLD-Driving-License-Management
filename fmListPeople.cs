using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BussinsLayer;

namespace DVLD_Project
{
    public partial class fmListPeople : Form
    {
        clsPersonBussinsLayer person ;
        private static DataTable _dataTabel;

        public fmListPeople()
        {
            InitializeComponent();
        }

        private void _RefreshPeopleList()
        {
            _dataTabel = clsPersonBussinsLayer.GetAllPerson();
            dataGridView1.DataSource = _dataTabel;
            lbNumberOfRecords.Text=_dataTabel.Rows.Count.ToString();
            dataGridView1.Columns["Gendor"].Visible = false;
            dataGridView1.Columns["ImagePath"].Visible = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            tbFilterByValue.Visible = (cmbFilterBy.Text != "None");
            if(tbFilterByValue.Visible)
            {
                tbFilterByValue.Text = "";
                tbFilterByValue.Focus();
            }


           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            fmAddNew f=new fmAddNew();
            f.ShowDialog();
        }

        private void cmsShowDetils_Click(object sender, EventArgs e)
        {
            fmAddEditShow form = new fmAddEditShow(Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value));
            form.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not implemented yet.");
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is not implemented yet.");
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            person = new clsPersonBussinsLayer();
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            if (MessageBox.Show("Are you sure you want to delete person[" + id + "] ", "Warring", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (person.DeletePerson(id))
                {
                    MessageBox.Show("Deleted Sussusfully.");
                    _RefreshPeopleList();
                }
                else
                {
                    MessageBox.Show("Something went wrong try Again.");
                }
            }
        }

        private void fmManagePeople_Load(object sender, EventArgs e)
        {

        }

        private void addNewPersonToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fmAddNew f = new fmAddNew();
            f.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmAddNew from=new fmAddNew(Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value));
            from.ShowDialog();
            _RefreshPeopleList();
        }

        private void fmManagePeople_Load_1(object sender, EventArgs e)
        {
            _dataTabel = clsPersonBussinsLayer.GetAllPerson();
            dataGridView1.DataSource = _dataTabel;
            cmbFilterBy.SelectedIndex = 0;
            lbNumberOfRecords.Text = dataGridView1.Rows.Count.ToString();
            dataGridView1.Columns["Gendor"].Visible = false;
            dataGridView1.Columns["ImagePath"].Visible = false;


            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "Person ID";
                dataGridView1.Columns[0].Width = 110;

                dataGridView1.Columns[1].HeaderText = "National No.";
                dataGridView1.Columns[1].Width = 120;

                dataGridView1.Columns[2].HeaderText = "First Name";
                dataGridView1.Columns[2].Width = 120;


                dataGridView1.Columns[3].HeaderText = "Second Name";
                dataGridView1.Columns[3].Width = 140;

                dataGridView1.Columns[4].HeaderText = "Third Name ";
                dataGridView1.Columns[4].Width = 120;

                dataGridView1.Columns[5].HeaderText = "Last Name";
                dataGridView1.Columns[5].Width = 120;

                dataGridView1.Columns[6].HeaderText = "Date Of Birth";
                dataGridView1.Columns[6].Width = 120;

                dataGridView1.Columns[9].HeaderText = "Address ";
                dataGridView1.Columns[9].Width = 120;

                dataGridView1.Columns[8].HeaderText = "Gender";
                dataGridView1.Columns[8].Width = 120;

                dataGridView1.Columns[10].HeaderText = "Phone";
                dataGridView1.Columns[10].Width = 120;

                dataGridView1.Columns[9].HeaderText = "Address";
                dataGridView1.Columns[9].Width = 200;

               


            }
        }

        private void lbNumberOfRecords_Click(object sender, EventArgs e)
        {
        }

        private void tbFilterByValue_TextChanged(object sender, EventArgs e)
        {
            string FilterCoulmn = "";
            switch (cmbFilterBy.Text)
            {
                case "Person ID":
                    FilterCoulmn = "PersonID";
                    break;

                case "National No.":
                    FilterCoulmn = "NationalNo";
                    break;

                case "First Name":
                    FilterCoulmn = "FirstName";
                    break;


                case "Second Name":
                    FilterCoulmn = "SecondName";
                    break;


                case "Third Name":
                    FilterCoulmn = "ThirdName";
                    break;

                case "Last Name":
                    FilterCoulmn = "LastName";
                    break;

                case "Nationality":
                    FilterCoulmn = "NationalityCountryID";
                    break;

                case "Email":
                    FilterCoulmn = "Email";
                    break;

                case "Phone":
                    FilterCoulmn = "Phone";
                    break;


                case "Gender":
                    FilterCoulmn = "Gendor";
                    break;
                   

                case "Date Of Birth":
                    FilterCoulmn = "DateOfBirth";
                    break;


                default:
                    FilterCoulmn = "None";
                    break;
            }
            if (tbFilterByValue.Text.Trim() == "" || FilterCoulmn == "None")
            {
                _dataTabel.DefaultView.RowFilter = "";
                lbNumberOfRecords.Text = dataGridView1.Rows.Count.ToString();
                return;
            }
            if (FilterCoulmn == "PersonID"||FilterCoulmn== "NationalityCountryID")
                _dataTabel.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterCoulmn,tbFilterByValue.Text);
            else
                _dataTabel.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterCoulmn, tbFilterByValue.Text);
            lbNumberOfRecords.Text = dataGridView1.Rows.Count.ToString();
        }
    }
}
