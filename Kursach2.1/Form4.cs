using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.NetworkInformation;

namespace Kursach2._1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            listView1.Clear();
            var ni = new Dictionary<string, List<string>>();
            var adapt = NetworkInterface.GetAllNetworkInterfaces();

            var Names = new List<string>();
            var IDs = new List<string>();
            var Descs = new List<string>();
            var ITypes = new List<string>();
            var PhAdrs = new List<string>();
            var Status = new List<string>();
            var Speed = new List<string>();
            var Recieved = new List<string>();
            var Sent = new List<string>();
            foreach ( var i in adapt)
            {
                IDs.Add(i.Id);
                Names.Add(i.Name);
                Descs.Add(i.Description);
                ITypes.Add(i.NetworkInterfaceType.ToString());
                PhAdrs.Add(i.GetPhysicalAddress().ToString());
                Status.Add(i.OperationalStatus.ToString());
                Speed.Add(i.Speed.ToString());

                IPInterfaceStatistics stats = i.GetIPStatistics();
                Recieved.Add(stats.BytesReceived.ToString());
                Sent.Add(stats.BytesSent.ToString());
            }
            ni["Имя"] = Names;
            ni["ID"] = IDs;
            ni["Описание"] = Descs;
            ni["Тип интерфейса"] = ITypes;
            ni["Физический адрес"] = PhAdrs;
            ni["Статус"] = Status;
            ni["Скорость"] = Speed;
            ni["Получено"] = Recieved;
            ni["Отправлено"] = Sent;

            Load4(listView1, ni);
        }

        public static void Load4(ListView listView, Dictionary<string, List<string>> data)
        {
            listView.View = View.Details;
            listView.GridLines = true;
            listView.FullRowSelect = true;

            foreach (var pair in data)
            {
                var column = new ColumnHeader();
                column.Text = pair.Key;

                if (column.Text == "Имя")
                    column.Width = 200;
                else if (column.Text == "ID")
                    column.Width = 250;
                else if (column.Text == "Описание")
                    column.Width = 220;
                else if (column.Text == "Тип интерфейса")
                    column.Width = 100;
                else if (column.Text == "Физический адрес")
                    column.Width = 120;
                else if (column.Text == "Статус")
                    column.Width = 60;
                else if (column.Text == "Скорость")
                    column.Width = 80;
                else if (column.Text == "Получено")
                    column.Width = 80;
                else if (column.Text == "Отправлено")
                    column.Width = 80;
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
