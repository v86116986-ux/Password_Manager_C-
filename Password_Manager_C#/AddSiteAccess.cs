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
    public partial class AddSiteAccess : Form
    {
        public AddSiteAccess()
        {
            InitializeComponent();
            categoryBox.DataSource = Enum.GetValues(typeof(SiteCategory));
        }

        public WebsiteAccess Access
        {
            get
            {
                WebsiteAccess access = new WebsiteAccess();
                access.SiteName = nameBox.Text;
                access.Url = urlBox.Text;
                access.Login = loginBox.Text;
                access.Password = passwordBox.Text;
                access.Category = (SiteCategory)categoryBox.SelectedItem;
                return access;
            }
        }
    }
}
