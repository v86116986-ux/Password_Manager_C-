using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Models
{
    public class WebsiteAccess
    {
        public string SiteName { get; set; }
        public string Url { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public SiteCategory Category { get; set; }

        public override string ToString()
        {
            return $"{SiteName} ({Category}) - {Login}";
        }
    }
}