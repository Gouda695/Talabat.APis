using Talabat.APis.DTOs;

namespace Talabat.APis.Helpers
{
    public class Pagination<T>
    {
        

        public Pagination(int pageIndex, int pageSize, IReadOnlyList<T> mappedProduct , int count)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Data = mappedProduct;
            Count = count;
        }

        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int Count { get; set; }
        public IReadOnlyList<T> Data { get; set; }
    }
}
