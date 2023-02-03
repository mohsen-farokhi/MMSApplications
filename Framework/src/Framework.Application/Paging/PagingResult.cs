namespace Framework.Application.Paging;

public class PagingResult<T>
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public IReadOnlyCollection<T> Result { get; set; } = new List<T>();
}