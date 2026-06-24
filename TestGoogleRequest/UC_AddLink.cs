using SearchSHARE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace TestGoogleRequest
{
    public partial class UC_AddLink : UserControl
    {
        public ResultDto result { get; set; }
        public UC_AddLink()
        {
            InitializeComponent();
        }

        private void UC_AddLink_Load(object sender, EventArgs e)
        {
            lblTitle.Text = result.Title;
            llblLink.Text = result.Link;
        }

        private async void llblLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //Process.Start(new ProcessStartInfo
            //{
            //    FileName = llblLink.Text,
            //    UseShellExecute = true
            //});
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(llblLink.Text);
            if((int)(response.StatusCode) == 403)
            {
                MessageBox.Show("تو ایرانی هستی");
            }
            else
            {
                string html = await response.Content.ReadAsStringAsync();
                MessageBox.Show(html);
            }
        }
    }
}
