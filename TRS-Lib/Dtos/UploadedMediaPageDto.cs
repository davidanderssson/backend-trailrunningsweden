namespace TRS_Lib.Dtos;

public class UploadedMediaPageDto
{
    /// <summary>The media on this page, newest first.</summary>
    public required List<UploadedMediaDto> Items { get; set; }

    /// <summary>The page number, starting at 1.</summary>
    /// <example>1</example>
    public int Page { get; set; }

    /// <summary>The most items a page holds.</summary>
    /// <example>20</example>
    public int PageSize { get; set; }

    /// <summary>The number of uploaded media on all pages.</summary>
    /// <example>57</example>
    public int TotalCount { get; set; }

    /// <summary>The number of pages.</summary>
    /// <example>3</example>
    public int TotalPages { get; set; }
}
