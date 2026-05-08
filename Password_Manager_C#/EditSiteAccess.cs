using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class EditSiteAccess : Form
    {
        private WebsiteAccess _access;

        public EditSiteAccess(WebsiteAccess accessToEdit)
        {
            InitializeComponent();
            _access = accessToEdit;
            categoryBox.DataSource = Enum.GetValues(typeof(SiteCategory));
            FillFields();
        }

        private void FillFields()
        {
            nameBox.Text = _access.SiteName;
            urlBox.Text = _access.Url;
            loginBox.Text = _access.Login;
            passwordBox.Text = _access.Password;
            categoryBox.SelectedItem = _access.Category;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            _access.SiteName = nameBox.Text;
            _access.Url = urlBox.Text;
            _access.Login = loginBox.Text;
            _access.Password = passwordBox.Text;
            _access.Category = (SiteCategory)categoryBox.SelectedItem;

            this.DialogResult = DialogResult.OK;
        }
    }
}
