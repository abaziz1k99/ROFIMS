using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ViewModels
{
    public class Pagination
    {
        public int page_no { get; set; } = 1;
        // int (not byte) so callers can request large page sizes like
        // 100 / 1000 — dynamic-search and similar lazy tables cap to
        // a reasonable max (e.g. 10000) in the query layer.
        public int row_per_page { get; set; } = 20;
    }
    public static class Paging
    {
        public static int pages { get; set; } = 1;
        public static int rows { get; set; } = 20;
    }
    public class Pages
    {
        public int Rows { get; set; }    
        public  int TotalPages { get; set;}
    }
 
}
