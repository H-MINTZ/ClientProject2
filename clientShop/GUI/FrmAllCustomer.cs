using clientShop.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clientShop.GUI
{
    public partial class FrmAllCustomer : Form
    {
        List<Customers> lstCustomers;
        Connect con;
        public FrmAllCustomer()
        {
            InitializeComponent();
            con= new Connect(); 
        }

        private async void FrmAllCustomer_Load(object sender, EventArgs e)
        {
            lstCustomers= await con.GetAllCustomer();   
            dgvAllCustomer.DataSource =lstCustomers.Where(x=>x.Status==true).Select(x => new
            {
                x.CustomerId,
               name= x.Firstname+" "+x.Lastname,
                x.Phone,
                x.Email,
               address= x.Address+" "+x.City,
                x.CustomerNum
            }).ToList();    
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            dgvAllCustomer.DataSource = lstCustomers.Where(x=>x.CustomerId.IndexOf(txtId.Text)==0).Select(x => new
            {
                x.CustomerId,
                name = x.Firstname + " " + x.Lastname,
                x.Phone,
                x.Email,
                address = x.Address + " " + x.City,
                x.CustomerNum
            }).ToList();
        }

        private void txtCity_TextChanged(object sender, EventArgs e)
        {
            dgvAllCustomer.DataSource = lstCustomers.Where(x => x.City.Contains(txtCity.Text)).Select(x => new
            {
                x.CustomerId,
                name = x.Firstname + " " + x.Lastname,
                x.Phone,
                x.Email,
                address = x.Address + " " + x.City,
                x.CustomerNum
            }).ToList();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            dgvAllCustomer.DataSource = lstCustomers.Where(x =>(x.Firstname+" "+x.Lastname).Contains(txtName.Text)) .Select(x => new
            {
                x.CustomerId,
                name = x.Firstname + " " + x.Lastname,
                x.Phone,
                x.Email,
                address = x.Address + " " + x.City,
                x.CustomerNum
            }).ToList();
        }

        private void txtMail_TextChanged(object sender, EventArgs e)
        {
            dgvAllCustomer.DataSource = lstCustomers.Where(x => (x.Email).Contains(txtMail.Text)).Select(x => new
            {
                x.CustomerId,
                name = x.Firstname + " " + x.Lastname,
                x.Phone,
                x.Email,
                address = x.Address + " " + x.City,
                x.CustomerNum
            }).ToList();
        }
    }
}
