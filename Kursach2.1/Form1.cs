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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //-----cpu
            if (comboBox1.Text == "CPU")
            {
                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 200);
                listView1.Columns.Add("Значение", 380);
                var cpu1 = Info.OutRes("Процессор: ", Info.GetInfo("Win32_Processor", "Name"));
                foreach (var pair in cpu1)
                {
                    listView1.Items.Add(new ListViewItem(new[] {pair.Key, pair.Value }));
                }
                var cpu2 = Info.OutRes("Производитель: ", Info.GetInfo("Win32_Processor", "Manufacturer"));
                foreach (var pair in cpu2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var cpu3 = Info.OutRes("Описание: ", Info.GetInfo("Win32_Processor", "Description"));
                foreach (var pair in cpu3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var cpu4 = Info.OutRes("Кэш L2 (в байтах): ", Info.GetInfo("Win32_Processor", "L2CacheSize"));
                foreach (var pair in cpu4)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var cpu5 = Info.OutRes("Кэш L3 (в байтах): ", Info.GetInfo("Win32_Processor", "L3CacheSize"));
                foreach (var pair in cpu5)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var cpu6 = Info.OutRes("Емкость нагрузки процессора (в %):", Info.GetInfo("Win32_Processor", "LoadPercentage"));
                foreach (var pair in cpu6)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var cpu7 = Info.OutRes("Скорость процессора (в МГц): ", Info.GetInfo("Win32_Processor", "CurrentClockSpeed"));
                foreach (var pair in cpu7)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var cpu8 = Info.OutRes("Макс. скорость процессора (в МГц): ", Info.GetInfo("Win32_Processor", "MaxClockSpeed"));
                foreach (var pair in cpu8)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }

                

                //label1.Text = string.Join(Environment.NewLine,
                //    Info.OutputResult("Процессор: ", Info.GetInfo("Win32_Processor", "Name")));
                //label2.Text = string.Join(Environment.NewLine,
                //    Info.OutputResult("Производитель: ", Info.GetInfo("Win32_Processor", "Manufacturer")));
                //label3.Text = string.Join(Environment.NewLine,
                //    Info.OutputResult("Описание: ", Info.GetInfo("Win32_Processor", "Description")));
                //label5.Text = string.Join(Environment.NewLine,
                //    Info.OutputResult("Кэш L2 (в байтах): ", Info.GetInfo("Win32_Processor", "L2CacheSize")));
                //label6.Text = string.Join(Environment.NewLine,
                //    Info.OutputResult("Кэш L3 (в байтах): ", Info.GetInfo("Win32_Processor", "L3CacheSize")));
                //label9.Text = string.Join(Environment.NewLine,
                //    Info.OutputResult("Емкость нагрузки процессора (в %): ", 
                //    Info.GetInfo("Win32_Processor", "LoadPercentage")));
                //label11.Text = string.Join(Environment.NewLine,
                //    Info.OutputResult("Скорость процессора (в МГц): ", Info.GetInfo("Win32_Processor", "CurrentClockSpeed")));
                //label15.Text = string.Join(Environment.NewLine, 
                //    Info.OutputResult("Макс. скорость процессора (в МГц): ", Info.GetInfo("Win32_Processor", "MaxClockSpeed")));


                //попробовать textbox или listbox вместо этой еботни
                //также придумать как сузить (разделить на строки) эти
                //боксы (начальную строку с описанием дальнейших данных)
                //идея - if строка > какого нибудь значения 
                //          то после ближайшего пробела перед этим значением добавляем "\n"
            }

            //-------gpu
            else if (comboBox1.Text == "GPU")
            {
                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 200);
                listView1.Columns.Add("Значение", 380);

                var gpu1 = Info.OutRes("Видеокарта: ", Info.GetInfo("Win32_VideoController", "Name"));
                foreach (var pair in gpu1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var gpu2 = Info.OutRes("Видеопроцессор: ", Info.GetInfo("Win32_VideoController", "VideoProcessor"));
                foreach (var pair in gpu2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var gpu3 = Info.OutRes("Версия драйвера: ", Info.GetInfo("Win32_VideoController", "DriverVersion"));
                foreach (var pair in gpu3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var gpu4 = Info.OutRes("Количество цветов: ", Info.GetInfo("Win32_VideoController", "CurrentNumberOfColors"));
                foreach (var pair in gpu4)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var gpu5 = Info.OutRes("Видеокарта биты/пикс.: ", Info.GetInfo("Win32_VideoController", "CurrentBitsPerPixel"));
                foreach (var pair in gpu5)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var gpu6 = Info.OutRes("Объем видеопамяти (в байтах): ", Info.GetInfo("Win32_VideoController", "AdapterRAM"));
                foreach (var pair in gpu6)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var gpu7 = Info.OutRes("Видеокарта макс частота обн.: ", Info.GetInfo("Win32_VideoController", "MaxRefreshRate"));
                foreach (var pair in gpu7)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var gpu8 = Info.OutRes("Статус: ", Info.GetInfo("Win32_VideoController", "Status"));
                foreach (var pair in gpu8)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //--------system
            else if (comboBox1.Text == "System")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 200);
                listView1.Columns.Add("Значение", 380);

                button1.Visible = true;
                button1.Enabled = true;
                button1.Text = "Автозапуск";

                button2.Visible = true;
                button2.Enabled = true;
                button2.Text = "Процессы";

                var sys1 = Info.OutRes("Computer system: ", Info.GetInfo("Win32_ComputerSystem", "Name"));
                foreach (var pair in sys1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var sys2 = Info.OutRes("Operating system: ", Info.GetInfo("Win32_OperatingSystem", "Name"));
                foreach (var pair in sys2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var sys3 = Info.OutRes("Часовой пояс системы: ", Info.GetInfo("Win32_TimeZone", "Caption"));
                foreach (var pair in sys3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                //Процессы в отдельное окно
                //
                //var sys6 = Info.OutputResult("Команда: ", Info.GetInfo("Win32_StartupCommand", "Name"));
                //foreach (var pair in sys6)
                //{
                //    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                //}
                //var sys5 = Info.OutputResult("Команда: ", Info.GetInfo("Win32_StartupCommand", "Command"));
                //foreach (var pair in sys5)
                //{
                //    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                //}
                //var sys4 = Info.OutputResult("Пользователь: ", Info.GetInfo("Win32_StartupCommand", "User"));
                //foreach (var pair in sys4)
                //{
                //    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                //}
                //var sys7 = Info.OutputResult("Скорость процессора (в МГц): ", Info.GetInfo("Win32_Processor", "CurrentClockSpeed"));
                //foreach (var pair in sys7)
                //{
                //    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                //}
                //var sys8 = Info.OutputResult("Макс. скорость процессора (в МГц): ", Info.GetInfo("Win32_Processor", "MaxClockSpeed"));
                //foreach (var pair in sys8)
                //{
                //    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                //}
            }

            //---------harddrive
            else if (comboBox1.Text == "Hard Drive")
            {
                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 200);
                listView1.Columns.Add("Значение", 380);

                var hd1 = Info.OutRes("Жесткий диск: ", Info.GetInfo("Win32_DiskDrive", "Caption"));
                foreach (var pair in hd1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var hd2 = Info.OutRes("Объем: ", Info.GetInfo("Win32_DiskDrive", "Size"));
                foreach (var pair in hd2)
                {
                    string Gbval;
                    if (long.TryParse(pair.Value, out long bytes))
                    {
                        double gb = bytes / (1024.0 * 1024.0 * 1024.0);
                        Gbval = gb.ToString("F2") + " ГБ";
                    }
                    else
                    {
                        Gbval = "Ошибка перевода";
                    }
                        listView1.Items.Add(new ListViewItem(new[] { pair.Key, Gbval }));
                }
                var hd3 = Info.OutRes("Разделения: ", Info.GetInfo("Win32_DiskDrive", "Partitions"));
                foreach (var pair in hd3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var hd4 = Info.OutRes("Цилиндры: ", Info.GetInfo("Win32_DiskDrive", "TotalCylinders"));
                foreach (var pair in hd4)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var hd5 = Info.OutRes("Головки: ", Info.GetInfo("Win32_DiskDrive", "TotalHeads"));
                foreach (var pair in hd5)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var hd6 = Info.OutRes("Секторы: ", Info.GetInfo("Win32_DiskDrive", "TotalSectors"));
                foreach (var pair in hd6)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var hd7 = Info.OutRes("Дорожки: ", Info.GetInfo("Win32_DiskDrive", "TotalTracks"));
                foreach (var pair in hd7)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var hd8 = Info.OutRes("Статус диска: ", Info.GetInfo("Win32_DiskDrive", "Status"));
                foreach (var pair in hd8)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var hd9 = Info.OutRes("Серийный номер: ", Info.GetInfo("Win32_DiskDrive", "SerialNumber"));
                foreach (var pair in hd9)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //-----------network
            else if (comboBox1.Text == "Network")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 200);
                listView1.Columns.Add("Значение", 380);

                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = true;
                button1.Enabled = true;
                button1.Text = "Подробнее";

                var na1 = Info.OutRes("Сетевой адаптер:", Info.GetInfo("Win32_NetworkAdapter", "Name"));
                foreach (var pair in na1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var na2 = Info.OutRes("Производитель:", Info.GetInfo("Win32_NetworkAdapter", "Manufacturer"));
                foreach (var pair in na2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var na3 = Info.OutRes("Служебное имя:", Info.GetInfo("Win32_NetworkAdapterConfiguration", "ServiceName"));
                foreach (var pair in na3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //--------------battery
            else if (comboBox1.Text == "Battery")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 220);
                listView1.Columns.Add("Значение", 380);

                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                var b1 = Info.OutRes("Батарея: ", Info.GetInfo("Win32_Battery", "Name"));
                foreach (var pair in b1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var b2 = Info.OutRes("Батарея: ", Info.GetInfo("Win32_Battery", "Caption"));
                foreach (var pair in b2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var b3 = Info.OutRes("Примерный оставшийся заряд: ", Info.GetInfo("Win32_Battery", "EstimatedChargeRemaining"));
                foreach (var pair in b3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var b4 = Info.OutRes("Примерное время работы (в минутах): ", Info.GetInfo("Win32_Battery", "EstimatedRunTime"));
                foreach (var pair in b4)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var b5 = Info.OutRes("Статус батареи: ", Info.GetInfo("Win32_Battery", "Status"));
                foreach (var pair in b5)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var b6 = Info.OutRes("Напряжение батареи: ", Info.GetInfo("Win32_Battery", "DesignVoltage"));
                foreach (var pair in b6)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //----------------display
            else if (comboBox1.Text == "Display")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 220);
                listView1.Columns.Add("Значение", 380);

                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                var d1 = Info.OutRes("Монитор: ", Info.GetInfo("Win32_DesktopMonitor", "Name"));
                foreach (var pair in d1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var d2 = Info.OutRes("Статус монитора: ", Info.GetInfo("Win32_DesktopMonitor", "Status"));
                foreach (var pair in d2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var d3 = Info.OutRes("Текущая частота обновления: ", Info.GetInfo("Win32_VideoController", "CurrentRefreshRate"));
                foreach (var pair in d3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var d4 = Info.OutRes("Биты на пиксель: ", Info.GetInfo("Win32_DisplayControllerConfiguration", "BitsPerPixel"));
                foreach (var pair in d4)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var d5 = Info.OutRes("Режим видео: ", Info.GetInfo("Win32_DisplayControllerConfiguration", "VideoMode"));
                foreach (var pair in d5)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //--------------------BIOS
            else if (comboBox1.Text == "BIOS")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 220);
                listView1.Columns.Add("Значение", 380);

                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                var bi1 = Info.OutRes("BIOS:", Info.GetInfo("Win32_BIOS", "Name"));
                foreach (var pair in bi1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var bi2 = Info.OutRes("Производитель:", Info.GetInfo("Win32_BIOS", "Manufacturer"));
                foreach (var pair in bi2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var bi3 = Info.OutRes("Статус:", Info.GetInfo("Win32_BIOS", "Status"));
                foreach (var pair in bi3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var bi4 = Info.OutRes("Язык:", Info.GetInfo("Win32_BIOS", "CurrentLanguage"));
                foreach (var pair in bi4)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //----------------cachememory
            else if (comboBox1.Text == "Cache Memory")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 220);
                listView1.Columns.Add("Значение", 380);

                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                var c1 = Info.OutRes("Уровни кэша:", Info.GetInfo("Win32_CacheMemory", "Level"));
                foreach (var pair in c1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var c2 = Info.OutRes("Максимальный размер (кбайт):", Info.GetInfo("Win32_CacheMemory", "MaxCacheSize"));
                foreach (var pair in c2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var c3 = Info.OutRes("Статус:", Info.GetInfo("Win32_CacheMemory", "Status"));
                foreach (var pair in c3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //-----------------------sound
            else if (comboBox1.Text == "Sound")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 220);
                listView1.Columns.Add("Значение", 380);

                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                var s1 = Info.OutRes("Звуковое устройство:", Info.GetInfo("Win32_SoundDevice", "Name"));
                foreach (var pair in s1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var s2 = Info.OutRes("Производитель:", Info.GetInfo("Win32_SoundDevice", "Manufacturer"));
                foreach (var pair in s2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var s3 = Info.OutRes("Статус:", Info.GetInfo("Win32_SoundDevice", "Status"));
                foreach (var pair in s3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //---------------------------USB
            else if (comboBox1.Text == "USB")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 220);
                listView1.Columns.Add("Значение", 380);

                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                var u1 = Info.OutRes("USB: ", Info.GetInfo("Win32_USBController", "Name"));
                foreach (var pair in u1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var u2 = Info.OutRes("Название: ", Info.GetInfo("Win32_USBController", "Manufacturer"));
                foreach (var pair in u2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var u3 = Info.OutRes("Статус USB: ", Info.GetInfo("Win32_USBController", "Status"));
                foreach (var pair in u3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }

            //--------------------othercomponents
            else if (comboBox1.Text == "Other Components")
            {
                listView1.Columns.Clear();
                listView1.Items.Clear();
                listView1.Columns.Add("Свойство", 220);
                listView1.Columns.Add("Значение", 380);

                button2.Visible = false;
                button2.Enabled = false;

                button1.Visible = false;
                button1.Enabled = false;

                var o1 = Info.OutRes("Вентилятор: ", Info.GetInfo("Win32_Fan", "Name"));
                foreach (var pair in o1)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var o2 = Info.OutRes("Статус вентилятора: ", Info.GetInfo("Win32_Fan", "Status"));
                foreach (var pair in o2)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var o3 = Info.OutRes("Клавиатура: ", Info.GetInfo("Win32_Keyboard", "Name"));
                foreach (var pair in o3)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var o4 = Info.OutRes("Описание клавиатуры: ", Info.GetInfo("Win32_Keyboard", "Description"));
                foreach (var pair in o4)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var o5 = Info.OutRes("Раскладка клавиатуры: ", Info.GetInfo("Win32_Keyboard", "Layout"));
                foreach (var pair in o5)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var o6 = Info.OutRes("Статус клавиатуры: ", Info.GetInfo("Win32_Keyboard", "Status"));
                foreach (var pair in o6)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var o7 = Info.OutRes("Мышь: ", Info.GetInfo("Win32_PointingDevice", "Name"));
                foreach (var pair in o7)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var o8 = Info.OutRes("Мышь: ", Info.GetInfo("Win32_PointingDevice", "Manufacturer"));
                foreach (var pair in o8)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
                var o9 = Info.OutRes("Мышь: ", Info.GetInfo("Win32_PointingDevice", "Status"));
                foreach (var pair in o9)
                {
                    listView1.Items.Add(new ListViewItem(new[] { pair.Key, pair.Value }));
                }
            }
            //Попробовать добавить к каждому элементу доп инфо или через отдельное окно с помощью библиотеки с датчиками2
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            Form2 form2 = new Form2();
            if (comboBox1.Text == "System")
            {
                form2.Show();
            }
            else if (comboBox1.Text == "Network")
            {
                form4.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            if (comboBox1.Text == "System")
            {
                form3.Show();
            }
        }
    }
}
