namespace VideoCatalogue.Models;

public class MediaModel
{
    public required string Name { get; set; }

    public long SizeBytes { get; set; }

    public required string Url { get; set; }
}
