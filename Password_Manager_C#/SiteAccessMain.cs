using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class SiteAccessMain : Form
    {
        private readonly List<WebsiteAccess> ListAccesses;

        public SiteAccessMain()
        {
            InitializeComponent();
            ListAccesses = new List<WebsiteAccess>();
        }

        private void RefreshListBox()
        {
            listBox1.Items.Clear();
            foreach (WebsiteAccess access in ListAccesses)
            {
                listBox1.Items.Add(access);
            }
            UpdateStatusCount();
        }

        private void UpdateStatusCount()
        {
            toolStripStatusCountAccess.Text = ListAccesses.Count.ToString();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddSiteAccess form = new AddSiteAccess();
            if (form.ShowDialog() == DialogResult.OK)
            {
                ListAccesses.Add(form.Access);
                RefreshListBox();
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (ListAccesses.Count == 0)
                return;

            int index = listBox1.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Ничего не выбрано...", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            WebsiteAccess selected = ListAccesses[index];
            EditSiteAccess editForm = new EditSiteAccess(selected);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                RefreshListBox();
                MessageBox.Show("Данные обновлены!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Ничего не выбрано...", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ListAccesses.RemoveAt(index);
            RefreshListBox();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (FileStream fs = File.Open(
                    saveFileDialog.FileName, FileMode.OpenOrCreate, FileAccess.Write))
                {
                    JsonSerializer.Serialize(fs, ListAccesses);
                }
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (FileStream fs = File.OpenRead(openFileDialog.FileName))
                {
                    List<WebsiteAccess> loaded = JsonSerializer.Deserialize<List<WebsiteAccess>>(fs);
                    if (loaded != null)
                    {
                        ListAccesses.Clear();
                        ListAccesses.AddRange(loaded);
                        RefreshListBox();
                    }
                }
            }
        }

        // Сортировка
        private void SortAccesses(Func<WebsiteAccess, IComparable> keySelector)
        {
            var sorted = ListAccesses.OrderBy(keySelector).ToList();
            ListAccesses.Clear();
            ListAccesses.AddRange(sorted);
            RefreshListBox();
        }

        private void sortBySiteNameMenuItem_Click(object sender, EventArgs e)
        {
            SortAccesses(a => a.SiteName);
        }

        private void sortByLoginMenuItem_Click(object sender, EventArgs e)
        {
            SortAccesses(a => a.Login);
        }

        private void sortByPasswordMenuItem_Click(object sender, EventArgs e)
        {
            SortAccesses(a => a.Password);
        }

        private void sortByCategoryMenuItem_Click(object sender, EventArgs e)
        {
            SortAccesses(a => a.Category.ToString());
        }

        private void sortByUrlMenuItem_Click(object sender, EventArgs e)
        {
            SortAccesses(a => a.Url);
        }

        private void SiteAccessMain_Load(object sender, EventArgs e)
        {
        }
    }
}