namespace ReplaceAssy.Models
{
    public sealed class PdmVaultView
    {
        public PdmVaultView(string name, string localPath, bool isLoggedIn)
        {
            Name = name;
            LocalPath = localPath;
            IsLoggedIn = isLoggedIn;
        }

        public string Name { get; }

        public string LocalPath { get; }

        public bool IsLoggedIn { get; }

        public override string ToString()
        {
            string loginText = IsLoggedIn ? "logged in" : "not logged in";
            return string.IsNullOrWhiteSpace(LocalPath)
                ? Name + " (" + loginText + ")"
                : Name + " - " + LocalPath + " (" + loginText + ")";
        }
    }
}
