using BuyBooksOnline.Web.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BuyBooksOnline.Web.Services
{
    public interface ICatalogService
    {
        Task<IEnumerable<Book>> GetBooksAsync();
    }
}

