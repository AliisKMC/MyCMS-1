using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MyCMS.DataAccess.Data;

namespace MyCMS.Components
{
    public class SliderViewComponent:ViewComponent
    {
        private readonly MyDbContext context;
        public SliderViewComponent(MyDbContext context)
        {
            this.context = context;            
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var Results = context.Page.Where(p=>p.ShowInSlider).ToList();
            return View(Results);
        }
    }
}
