namespace F.IO.ZipLib.Zip
{
    using F.IO.ZipLib.Core;
    using System;
    using System.IO;
    using System.Text;

    public class WindowsNameTransform : INameTransform
    {
        private string baseDirectory_;
        private static readonly char[] InvalidEntryChars;
        private const int MaxPath = 260;
        private char replacementChar_;
        private bool trimIncomingPaths_;

        static WindowsNameTransform()
        {
            char[] invalidPathChars = Path.GetInvalidPathChars();
            int num = invalidPathChars.Length + 3;
            InvalidEntryChars = new char[num];
            Array.Copy(invalidPathChars, 0, InvalidEntryChars, 0, invalidPathChars.Length);
            InvalidEntryChars[num - 1] = '*';
            InvalidEntryChars[num - 2] = '?';
            InvalidEntryChars[num - 2] = ':';
        }

        public WindowsNameTransform()
        {
            this.replacementChar_ = '_';
        }

        public WindowsNameTransform(string baseDirectory)
        {
            this.replacementChar_ = '_';
            if (baseDirectory == null)
            {
                throw new ArgumentNullException("baseDirectory", "Directory name is invalid");
            }
            this.BaseDirectory = baseDirectory;
        }

        public static bool IsValidName(string name)
        {
            return (((name != null) && (name.Length <= 260)) && (string.Compare(name, MakeValidName(name, '_')) == 0));
        }

        public static string MakeValidName(string name, char replacement)
        {
            int num;
            if (name == null)
            {
                throw new ArgumentNullException("name");
            }
            name = WindowsPathUtils.DropPathRoot(name.Replace("/", @"\"));
            while ((name.Length > 0) && (name[0] == '\\'))
            {
                name = name.Remove(0, 1);
            }
            while ((name.Length > 0) && (name[name.Length - 1] == '\\'))
            {
                name = name.Remove(name.Length - 1, 1);
            }
            for (num = name.IndexOf(@"\\"); num >= 0; num = name.IndexOf(@"\\"))
            {
                name = name.Remove(num, 1);
            }
            num = name.IndexOfAny(InvalidEntryChars);
            if (num >= 0)
            {
                StringBuilder builder = new StringBuilder(name);
                while (num >= 0)
                {
                    builder[num] = replacement;
                    if (num >= name.Length)
                    {
                        num = -1;
                    }
                    else
                    {
                        num = name.IndexOfAny(InvalidEntryChars, num + 1);
                    }
                }
                name = builder.ToString();
            }
            if (name.Length > 260)
            {
                throw new PathTooLongException();
            }
            return name;
        }

        public string TransformDirectory(string name)
        {
            name = this.TransformFile(name);
            if (name.Length <= 0)
            {
                throw new ZipException("Cannot have an empty directory name");
            }
            while (name.EndsWith(@"\"))
            {
                name = name.Remove(name.Length - 1, 1);
            }
            return name;
        }

        public string TransformFile(string name)
        {
            if (name != null)
            {
                name = MakeValidName(name, this.replacementChar_);
                if (this.trimIncomingPaths_)
                {
                    name = Path.GetFileName(name);
                }
                if (this.baseDirectory_ != null)
                {
                    name = Path.Combine(this.baseDirectory_, name);
                }
                return name;
            }
            name = string.Empty;
            return name;
        }

        public string BaseDirectory
        {
            get
            {
                return this.baseDirectory_;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }
                this.baseDirectory_ = Path.GetFullPath(value);
            }
        }

        public char Replacement
        {
            get
            {
                return this.replacementChar_;
            }
            set
            {
                for (int i = 0; i < InvalidEntryChars.Length; i++)
                {
                    if (InvalidEntryChars[i] == value)
                    {
                        throw new ArgumentException("invalid path character");
                    }
                }
                if ((value == '\\') || (value == '/'))
                {
                    throw new ArgumentException("invalid replacement character");
                }
                this.replacementChar_ = value;
            }
        }

        public bool TrimIncomingPaths
        {
            get
            {
                return this.trimIncomingPaths_;
            }
            set
            {
                this.trimIncomingPaths_ = value;
            }
        }
    }
}

