namespace GymManagementApi.DTOs.Common;

public class PaginationQuery
{
    private int _page = 1;
    private int _pageSize = 5;

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value switch
        {
            < 1 => 5,
            > 20 => 20, 
            _ => value
        };
    }
}
