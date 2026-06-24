using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using SearchBLL;
using SearchSHARE;

namespace TestGoogleRequest
{
    public partial class Form1 : Form
    {
        ResultDto resultDto;
        SearchWordService wordService;
        ResultService resultService;
        public Form1()
        {
            InitializeComponent();
            resultDto = new ResultDto();
            wordService = new SearchWordService();
            resultService = new ResultService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!NetworkInterface.GetIsNetworkAvailable())
            {
                MessageBox.Show("لطفا از دسترسی خود به اینترنت مطمئن شوید", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text != "")
            {
                string query = txtSearch.Text;
                var result = await wordService.SearchWord(query);
                if(result.IsValid)
                {
                    var resultList = resultService.GetResults(result.Data);
                    if(resultList.IsValid)
                    {
                        flowLayoutPanel1.Controls.Clear();
                        for (int i = 0; i < resultList.Data.Count; i++)
                        {
                            UC_AddLink uc = new UC_AddLink();
                            uc.result = resultList.Data[i];
                            flowLayoutPanel1.Controls.Add(uc);
                        }
                    }
                    else
                        MessageBox.Show(resultList.Message);
                }
                else
                {
                    SearchWordDto searchWordDto = new SearchWordDto
                    {
                        KeyWord = txtSearch.Text,
                        NumberOfRequest = 1,
                        RiquestTime = DateTime.Now,
                    };
                    var res = await wordService.InsertAsync(searchWordDto);
                    if(res.IsValid)
                    {
                        int idWord = res.Data;
                        string url = $"https://duckduckgo.com/html/?q={Uri.EscapeDataString(query)}";

                        HttpClient client = new HttpClient();
                        string html = await client.GetStringAsync(url);

                        var matches = Regex.Matches(
                            html,
                            @"<a rel=""nofollow"" class=""result__a"" href=""(.*?)"".*?>(.*?)</a>"
                        );
                        List<ResultDto> results = new List<ResultDto>();
                        int i = 1;
                        flowLayoutPanel1.Controls.Clear();

                        foreach (Match m in matches)
                        {
                            string link = m.Groups[1].Value;
                            string title = Regex.Replace(m.Groups[2].Value, "<.*?>", "");

                            link = System.Net.WebUtility.HtmlDecode(link);

                            if (link.StartsWith("//"))
                                link = "https:" + link;

                            if (link.Contains("uddg="))
                            {
                                int start = link.IndexOf("uddg=") + 5;

                                string realLink = link.Substring(start);

                                int end = realLink.IndexOf("&");

                                if (end != -1)
                                    realLink = realLink.Substring(0, end);

                                link = Uri.UnescapeDataString(realLink);
                            }
                            results.Add(new ResultDto
                            {
                                Title = title,
                                Link = link,
                                Rank = i,
                                IdWord = idWord
                            });
                            i++;
                            resultDto.Title = title;
                            resultDto.Link = link;
                            UC_AddLink uc = new UC_AddLink();
                            uc.result = resultDto;
                            flowLayoutPanel1.Controls.Add(uc);
                        }
                        var r = await resultService.InsertAsync(results);
                        if(r.IsValid)
                        {
                            MessageBox.Show("ثبت شد");
                        }
                    }
                    else
                        MessageBox.Show(res.Message);
                }
            }
        }
    }
}
