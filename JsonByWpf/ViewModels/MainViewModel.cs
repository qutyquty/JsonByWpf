using JsonByWpf.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Win32; // WPF OpenFileDialog
using System.Windows.Forms;
using System.IO;
using JsonByWpf.Models;
using System.Text.Json; // WinForms FolderBrowserDialog
// WPF에서 using System.Windows.Forms; 추가 방법
// 프로젝트에서 마우스 오른쪽 버튼 클릭
// 팝업메뉴에서 [프로젝트 파일 편집] 클릭
// < ItemGroup > 안에 추가
// < FrameworkReference Include = "Microsoft.WindowsDesktop.App" />
// </ ItemGroup >

namespace JsonByWpf.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
		private readonly IniFile _ini;

		private string _title;
		public string Title
		{
			get => _title;
			set => SetProperty(ref _title, value);
		}

		private string _savedFolderName;
		public string SavedFolderName
		{
			get => _savedFolderName;
			set => SetProperty(ref _savedFolderName, value);
		}

		private string _selectedFoler;
		public string SelectedFolder
		{
			get => _selectedFoler;
			set => SetProperty(ref _selectedFoler, value);
		}


		private string _jsonFile;
		public string JsonFile
		{
			get => _jsonFile;
			set => SetProperty(ref _jsonFile, value);
		}

		public ObservableCollection<string> AddedFiles { get; set; }

		// Commands
		public ICommand SelectFolderCommand { get; }
		public ICommand AddFilesCommand { get; }
		public ICommand SaveCommand { get; }
		public ICommand AddJsonFileCommand { get; }

		public MainViewModel()
		{
			_ini = new IniFile("jals.ini");
			LoadIni();

            AddedFiles = new ObservableCollection<string>();

            SelectFolderCommand = new RelayCommand(SelectFolder, CanSelectFolder);
            AddFilesCommand = new RelayCommand(AddFiles, CanAddFiles);
			SaveCommand = new RelayCommand(Save, CanSave);
			AddJsonFileCommand = new RelayCommand(AddJsonFile, CanAddJsonFile);
        }

		private void LoadIni()
		{
			var dict = _ini.ReadAll();
			JsonFile = dict.ContainsKey("JsonFile") ? dict["JsonFile"] : "";
			SelectedFolder = dict.ContainsKey("SelectedFolder") ? dict["SelectedFolder"] : "";
		}

		private void SaveIni()
		{
			MessageBox.Show(JsonFile + "/" + SelectedFolder);
			var dict = new Dictionary<string, string>
			{
				{ "JsonFile", JsonFile },
				{ "SelectedFolder", SelectedFolder }
			};
			_ini.WriteAll(dict);
		}

		private void SelectFolder(object parameter)
		{
			using (var dialog = new FolderBrowserDialog())
			{
				if (dialog.ShowDialog() == DialogResult.OK)
				{
					SelectedFolder = dialog.SelectedPath;
				}
			}
		}

		private bool CanSelectFolder(object parameter)
		{
			return true;
		}

		private void AddFiles(object parameter)
		{
			var dialog = new Microsoft.Win32.OpenFileDialog
            {
				Multiselect = true,
				Filter = "Video Files|*.mp4;*.avi;*.mkv;*.mov|All Files|*.*"
			};

			if (dialog.ShowDialog() == true)
			{
				AddedFiles.Clear();
				foreach (var file in dialog.FileNames)
				{
                    AddedFiles.Add(file);
				}
			}
		}

        private bool CanAddFiles(object parameter)
        {
            return true;
        }

		private void Save(object parameter)
		{
			if (string.IsNullOrEmpty(SelectedFolder) || string.IsNullOrEmpty(SavedFolderName) ||
				string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(JsonFile))
			{
				MessageBox.Show("필수 항목이 모두 입력되지 않았습니다.");
				return;
			}

			string lastFolder = Path.GetFileName(SelectedFolder.TrimEnd(Path.DirectorySeparatorChar));

			string targetFolder = Path.Combine(SelectedFolder, SavedFolderName);
			Directory.CreateDirectory(targetFolder);

			// JSON 파일 읽기
			List<ShowingRecord> records = new List<ShowingRecord>();
			if (File.Exists(JsonFile))
			{
				string jsonText = File.ReadAllText(JsonFile);
				if (!string.IsNullOrWhiteSpace(jsonText))
				{
					records = JsonSerializer.Deserialize<List<ShowingRecord>>(jsonText);
				}
			}

			int newId = records.Any() ? records.Max(r => r.Id) + 1 : 1;

			// 영상 파일 저장
			List<string> savedFileNames = new List<string>();
			for (int i = 0; i < AddedFiles.Count; i++)
			{
				string ext = Path.GetExtension(AddedFiles[i]);
				string newFileName = $"{SavedFolderName}_{i + 1}{ext}";
				string destPath = Path.Combine(targetFolder, newFileName);

				File.Copy(AddedFiles[i], destPath, overwrite:true);

				// JSON에 기록할 상대 경로 (웹 접근용)
				string relativePath = $"/{lastFolder}/{SavedFolderName}/{newFileName}";
				savedFileNames.Add(relativePath);
			}

			// JSON에 기록
			var newRecord = new ShowingRecord
			{
				Id = newId,
				Title = Title,
				Videos = savedFileNames
			};

			records.Add(newRecord);

			// JSON 저장 시 글자 깨짐 방지 옵션
			var options = new JsonSerializerOptions
			{
				WriteIndented = true,
				Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
			};

			string updatedJson = JsonSerializer.Serialize(records, options);
			File.WriteAllText(JsonFile, updatedJson, System.Text.Encoding.UTF8);

			SaveIni(); // JsonFile, SelectedFolder를 ini에 저장
			MessageBox.Show("JSON 저장 완료!");
		}

		private bool CanSave(object parameter)
		{
			return true;
		}

		private void AddJsonFile(object paramter)
		{
			var dialog = new Microsoft.Win32.OpenFileDialog
			{
				Multiselect = false,
                Filter = "JSON Files|*.json"
			};

			if (dialog.ShowDialog() == true)
			{
				JsonFile = dialog.FileName;
            }
		}

		private bool CanAddJsonFile(object paramter)
		{
			return true;
		}
    }
}
