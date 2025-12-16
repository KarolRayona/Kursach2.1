using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kursach2._1
{
    public class Info
    {

        public static List<string> GetInfo(string WIN32_Class, string ClassItemField)
        {
            List<string> result = new List<string>();
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM " + WIN32_Class);
            try
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    if (obj[ClassItemField] != null)
                        result.Add(obj[ClassItemField].ToString());
                    else
                        result.Add("N/A");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public static Dictionary<string, string> OutRes(string info, List<string> result)
        {
            Dictionary<string, string> infoDict = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(info) && result.Count > 0)
            {
                for (int i = 0; i < result.Count; i++)
                {
                    string key = result.Count == 1 ? info : $"{info} [{i + 1}]";
                    infoDict[key] = result[i];
                }
            }
            else if (!string.IsNullOrWhiteSpace(info))
            {
                infoDict[info] = "Нет данных";
            }
            return infoDict;
        }
    }
}
