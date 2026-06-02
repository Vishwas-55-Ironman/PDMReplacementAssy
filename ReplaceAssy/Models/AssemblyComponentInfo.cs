using System.IO;

namespace ReplaceAssy.Models
{
    public sealed class AssemblyComponentInfo
    {
        public AssemblyComponentInfo(string name, string filePath)
        {
            Name = name;
            FilePath = filePath;
        }

        public string Name { get; }

        public string FilePath { get; }

        public string FileName
        {
            get { return Path.GetFileName(FilePath); }
        }

        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(FilePath) ? Name : Name + " - " + FileName;
        }
    }
}
