using Autodesk.Revit.DB;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementsNumbering.Models
{
    internal class NumirationSettings
    {
        public string NumberTemplate;
        public BuiltInCategory SelectedCategory;
        public double RowMaxOffset_mm;
        public bool BySelected;

        public double RowMaxOffset => RowMaxOffset_mm / 304.8;

        public NumirationSettings()
        {
            NumberTemplate = Defaults.DefaultNumberTemplate;
            SelectedCategory = BuiltInCategory.INVALID;
            RowMaxOffset_mm = 1000;
            BySelected = false;
        }

        public static bool TryLoad(out NumirationSettings settings)
        {
            settings = null;
            try
            {
                var path = GetSettingsPath();
                if (!File.Exists(path))
                    return false;

                var json = File.ReadAllText(path);
                settings = JsonConvert.DeserializeObject<NumirationSettings>(json);
                return settings != null;
            }
            catch
            {
                settings = null;
                return false;
            }
        }

        public void Save()
        {
            try
            {
                var path = GetSettingsPath();
                var dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var json = JsonConvert.SerializeObject(this, Formatting.Indented);
                File.WriteAllText(path, json);
            }
            catch
            { }
        }

        private static string GetSettingsPath()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "RevitNumbering", "settings.json");
        }
    }
}