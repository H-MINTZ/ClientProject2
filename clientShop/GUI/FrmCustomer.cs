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
    public partial class FrmCustomer : Form
    {
        Customers c;
        Connect con;
        List<Customers> lstCustomers;
        public FrmCustomer()
        {
            InitializeComponent();
            c=new Customers();
            con = new Connect();    
        }
        //פעולה שבודקת האם כל הנתונים תקינים
        public bool Check()
        {
            errorProvider1.Clear(); 
            bool b = true;
            //בדיקה תעודת זהות
            if(txtId.Text=="")
            {
                b = false;
                errorProvider1.SetError(txtId, "לא הקשת תעודת זהות");
            }
            else
                if(validation.LegalId(txtId.Text) == false)
               {
                b = false;
                errorProvider1.SetError(txtId, " תעודת זהות שגויה");
            }
            //בדיקת שם פרטי
            if(txtFirstName.Text== "")
            {
                b = false;
                errorProvider1.SetError(txtFirstName, "לא הקשת שם פרטי");
            }
            else
                if (validation.IsHebrew(txtFirstName.Text) == false)
            {
                b = false;
                errorProvider1.SetError(txtFirstName, "שם פרטי שגוי");
            }
            return b;
        }
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if(Check())
            {
                c.CustomerId = txtId.Text;
                c.Firstname = txtFirstName.Text;
                //c.Lastname = txtLastName.Text;
                //c.Phone = txtPhone.Text;
                //c.Email = txtEmail.Text;
                //c.Address = txtAddress.Text;
                //c.City = txtCity.Text;
                //c.Status = true;
                //c.CustomerNum = 0;
                con.AddCustomer(c);
            }
        }

        private async void FrmCustomer_Load(object sender, EventArgs e)
        {
            lstCustomers =await con.GetAllCustomer();
            label5.Text = (lstCustomers.Max(x => x.CustomerNum)+1).ToString();
        }
    }
}
