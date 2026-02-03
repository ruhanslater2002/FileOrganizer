

namespace FileOrganizer
{
    class FileSet
    {
        public string[] RootPaths;

        public FileSet(params string[] path)
        {
            RootPaths = path;
        }

        private string[] _GetFilePaths()
        {
            List<string> filePaths = new List<string>();

            try
            {
                foreach (string rootPath in RootPaths)
                {
                    filePaths.AddRange(Directory.GetFiles(rootPath, "*.*", SearchOption.AllDirectories));
                }

                return filePaths.ToArray();
            }
            catch
            {
                Console.WriteLine("\nDirectory not found..\n");
                throw new DirectoryNotFoundException();
            }
        }

        private List<FileInfo> _GetFileInfos()
        {
            string[] allFilePaths = _GetFilePaths();
            List<FileInfo> fileInfos = new List<FileInfo>();

            foreach (string filePath in allFilePaths)
            {
                FileInfo fileInfo = new FileInfo(filePath);
                fileInfos.Add(fileInfo);
            }

            return fileInfos;
        }

        private List<FileInfo> _getFilesDuplicates()
        {
            List<FileInfo> fileInfos = _GetFileInfos();

            List<string> seenFileNames = new List<string>();
            List<string> addedDuplicateNames = new List<string>();
            List<FileInfo> duplicateFileInfos = new List<FileInfo>();

            foreach (FileInfo fileInfo in fileInfos)
            {
                if (seenFileNames.Contains(fileInfo.Name))
                {
                    if (!addedDuplicateNames.Contains(fileInfo.Name))
                    {
                        foreach (FileInfo originalFileInfo in fileInfos)
                        {
                            if (originalFileInfo.Name == fileInfo.Name)
                            {
                                duplicateFileInfos.Add(originalFileInfo);
                                break;
                            }
                        }

                        addedDuplicateNames.Add(fileInfo.Name);
                    }

                    duplicateFileInfos.Add(fileInfo);
                }

                else
                {
                    seenFileNames.Add(fileInfo.Name);
                }
            }

            return duplicateFileInfos;
        }

        public void SortFileDuplicates()
        {
            List<FileInfo> fileDuplicateInfos = _getFilesDuplicates();

            List<string> processedNames = new List<string>();
            List<FileInfo> duplicatesToKeep = new List<FileInfo>();
            List<FileInfo> duplicatesToDelete = new List<FileInfo>();

            foreach (FileInfo file in fileDuplicateInfos)
            {
                if (processedNames.Contains(file.Name))
                    continue;

                DateTime newestTime = DateTime.MinValue;
                FileInfo? newestFile = null;

                foreach (FileInfo candidate in fileDuplicateInfos)
                {
                    if (candidate.Name == file.Name)
                    {

                        if (candidate.CreationTime > newestTime)
                        {
                            newestTime = candidate.CreationTime;
                            newestFile = candidate;
                        }
                    }
                }

                if (newestFile != null)
                {
                    duplicatesToKeep.Add(newestFile);

                    foreach (FileInfo candidate in fileDuplicateInfos)
                    {
                        if (candidate.Name == newestFile.Name &&
                            candidate.FullName != newestFile.FullName)
                        {
                            duplicatesToDelete.Add(candidate);
                        }
                    }
                }

                processedNames.Add(file.Name);
            }

            foreach (FileInfo file in duplicatesToKeep)
            {
                Console.WriteLine($"File to keep: {file.Name}, Creation {file.CreationTime}");
            }

            foreach (FileInfo file in duplicatesToDelete)
            {
                Console.WriteLine($"File to delete: {file.Name}, Creation {file.CreationTime}");
            }

            Console.Write("\n" + @"Do you wish to delete these files? Y\N: ");
            var userInput = Console.ReadLine();

            if (userInput == "Y" || userInput == "y")
            {
                Console.WriteLine("Deleting files..");
                foreach (FileInfo file in duplicatesToDelete)
                {
                    try
                    {
                        file.Delete();
                    }
                    catch (UnauthorizedAccessException)
                    {
                        Console.WriteLine($"Access denied: {file.FullName}");
                        break;
                    } 
                    catch (IOException ex)
                    {
                        Console.WriteLine($"IO error deleting {file.FullName}: {ex.Message}");
                        break;
                    }
                }

                Console.WriteLine("Files deleted.");
                Console.WriteLine("\nPress enter to exit.");
                Console.ReadLine();
            }

        }

    }
}
