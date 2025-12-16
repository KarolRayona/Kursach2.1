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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listView1.Clear();
            var rDate = Info.GetInfo("Win32_Process", "CreationDate");
            var nDate = new List<string>();
            foreach (var r in rDate)
            {
                var parsed = ParseDate(r);
                nDate.Add(parsed.HasValue ? parsed.Value.ToString("dd.MM.yyyy HH:mm:ss") : "Неверный формат");
            }

            var Time = Info.GetInfo("Win32_Process", "KernelModeTime");
            var Mins = new List<string>();
            foreach (var t in Time)
            {
                var converted = ConvSec(t);
                Mins.Add(converted.ToString());
            }


            var sc = new Dictionary<string, List<string>>();
            sc["Процесс"] = Info.GetInfo("Win32_Process", "Name");
            sc["Приоритет"] = Info.GetInfo("Win32_Process", "Priority");
            sc["Время работы(мин)"] = Mins;
            sc["Начало процесса"] = nDate;
            Load3(listView1, sc);

        }

        public static int ConvSec(string rTime)
        {
            double sec = double.Parse(rTime) / 100;
            double min = sec / 60;
            int result = (int)Math.Round(min) ;
            return result;
        }
        public static DateTime? ParseDate(string date)
        {
            if (string.IsNullOrWhiteSpace(date) || date.Length < 14)
                return null;
            try
            {
                int year = int.Parse(date.Substring(0, 4));
                int month = int.Parse(date.Substring(4, 2));
                int day = int.Parse(date.Substring(6, 2));
                int hour = int.Parse(date.Substring(8, 2));
                int minute = int.Parse(date.Substring(10, 2));
                int second = int.Parse(date.Substring(12, 2));

                return new DateTime(year, month, day, hour, minute, second);
            }

            catch 
            { 
            return null;
            }

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        public static void Load3(ListView listView, Dictionary<string, List<string>> data)
        {
            listView.View = View.Details;
            listView.GridLines = true;
            listView.FullRowSelect = true;

            foreach (var pair in data)
            {
                var column = new ColumnHeader();
                column.Text = pair.Key;

                if (column.Text == "Процесс")
                    column.Width = 200;
                else if (column.Text == "Приоритет")
                    column.Width = 67;
                else if (column.Text == "Время работы(мс)")
                    column.Width = 110;
                else if (column.Text == "Начало процесса")
                    column.Width = 300;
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
    }
}
