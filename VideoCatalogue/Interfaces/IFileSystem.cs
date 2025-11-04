namespace VideoCatalogue.Interfaces
{
    public interface IFileSystem
    {
        IEnumerable<string> EnumerateFiles(string path, string searchPattern, SearchOption search);
    }

    public class FileSystem : IFileSystem
    {
        public IEnumerable<string> EnumerateFiles(string path, string searchPattern, SearchOption search)
        {
            return Directory.EnumerateFiles(path, searchPattern, search);
        }
    }
}
