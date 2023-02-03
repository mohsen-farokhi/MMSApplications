namespace Framework.Application.Paging;

public abstract class PagingRequest
{
    public int PageIndex { get; set; }

    private int _pageSize;
    public int PageSize
    {
        get => _pageSize;
        set
        {
            if (value == 0)
                _pageSize = 10;
            else
                _pageSize = value;
        }
    }

    public int TotalCount { get; set; }

    private string[]? _orderBy;
    public string[] OrderBy
    {
        set => _orderBy = value;
        get => 
            _orderBy == null || 
            _orderBy.Length == 0 ? 
            new string[] { "Id Desc" } : _orderBy;
    }
}
