using MyCMS.Models.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCMS.DataAccess.Services
{
    public interface IPageService:IService<Page>
    {
        IEnumerable<Page> GetByCreateDate(int intTakeNumber);
    }
}
