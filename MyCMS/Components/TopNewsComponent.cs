using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MyCMS.DataAccess.Data;

namespace MyCMS.Components
{
    public class TopNewsComponent : ViewComponent
    {
        private readonly MyDbContext context;
        public TopNewsComponent(MyDbContext context)
        {
            this.context = context;            
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var Results = context.Page.OrderByDescending(p=>p.Visit).Take(4).ToList();
            return View(Results);
        }
    }
}
