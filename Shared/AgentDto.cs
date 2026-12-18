using System.ComponentModel;

namespace Shared
{
    public class AgentDto : INotifyPropertyChanged
    {
        private int _id = 0;
        private string _name = "";
        private string _faction = "";
        private string _attribute = "";
        private string _specialty = "";
        private string _rank = "A";
        private string _imageFile = "";

        public event PropertyChangedEventHandler? PropertyChanged;

        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string Faction
        {
            get { return _faction; }
            set
            {
                _faction = value;
                OnPropertyChanged(nameof(Faction));
            }
        }

        public string Attribute
        {
            get { return _attribute; }
            set
            {
                _attribute = value;
                OnPropertyChanged(nameof(Attribute));
            }
        }

        public string Specialty
        {
            get { return _specialty; }
            set
            {
                _specialty = value;
                OnPropertyChanged(nameof(Specialty));
            }
        }

        public string Rank
        {
            get { return _rank; }
            set
            {
                _rank = value;
                OnPropertyChanged(nameof(Rank));
            }
        }

        public string ImageFile
        {
            get { return _imageFile; }
            set
            {
                _imageFile = value;
                OnPropertyChanged(nameof(ImageFile));
                OnPropertyChanged(nameof(ImagePath));
            }
        }

        public string? ImagePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImageFile))
                    return null;
                string path = ImageFile;
                if (!Path.IsPathRooted(path))
                    path = Path.Combine(AppContext.BaseDirectory, "Assets", path);
                if (File.Exists(path))
                    return path;
                return null;
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
