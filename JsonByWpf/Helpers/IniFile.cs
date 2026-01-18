using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace JsonByWpf.Helpers
{
    public class IniFile
    {
        private readonly string _path;

        public IniFile(string path)
        {
            _path = path;

            // 파일 없으면 기본 구조 생성
            if (!File.Exists(_path))
            {
                var lines = new[]
                {
                    "[Settings]",
                    "JsonFile=",
                    "SelectedFolder="
                };
                File.WriteAllLines(_path, lines, Encoding.UTF8);
            }

        }

        public Dictionary<string, string> ReadAll()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in File.ReadAllLines(_path))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("["))
                    continue;

                var parts = line.Split('=', 2);
                var key = parts[0].Trim();
                var value = parts.Length > 1 ? parts[1].Trim() : "";
                dict[key] = value;
            }
            return dict;
        }

        public void WriteAll(Dictionary<string, string> values)
        {
            var lines = new List<string> { "[Settings]" };
            foreach (var kv in values)
            {
                lines.Add($"{kv.Key}={kv.Value}");
            }
            File.WriteAllLines(_path, lines, Encoding.UTF8);
        }

    }
}
