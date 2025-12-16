using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kursach2._1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
            
        }

        public static void Load2(ListView listView, Dictionary<string, List<string>> data)
        {
            listView.View = View.Details;
            listView.GridLines = true;
            listView.FullRowSelect = true;

            foreach (var pair in data)
            {
                var column = new ColumnHeader();
                column.Text = pair.Key;

                if (column.Text == "Автозагрузка")
                    column.Width = 300;
                else if (column.Text == "Пользователь")
                    column.Width = 110;
                else if (column.Text == "Путь")
                    column.Width = 500;
                else
                    column.Width = 250;

                listView.Columns.Add(column);
            }

            int maxRows = data.Values.Max(v => v.Count);

            for (int i = 0; i < maxRows; i++)
            {
                var row = new List<string>();
                foreach (var pair in data)
                {
                    if (i < pair.Value.Count)
                        row.Add(pair.Value[i]);
                    else
                        row.Add("-");
                }
                listView.Items.Add(new ListViewItem(row.ToArray()));
            }
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var sc = new Dictionary<string, List<string>>();
            listView1.Clear();
            sc["Автозагрузка"] = Info.GetInfo("Win32_StartupCommand", "Name");
            sc["Пользователь"] = Info.GetInfo("Win32_StartupCommand", "User");
            sc["Путь"] = Info.GetInfo("Win32_StartupCommand", "Command");
            Load2(listView1, sc);

        }
    }
}
