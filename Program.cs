

namespace FileOrganizer
{
    class Program
    {
        public static void Main(string[] args)
        {
            var fileSet = new FileSet(args);
            fileSet.SortFileDuplicates();
        }
    }
}