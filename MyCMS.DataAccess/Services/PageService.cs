using Microsoft.EntityFrameworkCore;
using MyCMS.DataAccess.Data;
using MyCMS.Models.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCMS.DataAccess.Services
{
    public class PageService:IPageService
    {
        private readonly MyDbContext _Context;
        private readonly DbSet<Page> tblPages;
        
        public PageService(MyDbContext Context)
        {
            _Context = Context;
            tblPages = Context.Page;
        }
        public int Add(Page entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(Page entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteById(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Page> GetAll()
        {
            IQueryable<Page> query = tblPages;
            return query.ToList();
        }

        public IEnumerable<Page> GetAllUsers(int pageId, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Page GetById(int? id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Page> GetByCreateDate(int intTakeNumber)
        {
            IQueryable<Page> query = tblPages.OrderByDescending(p => p.CreateDate).Take(intTakeNumber);
            return query.ToList();
        }

        public int PageCount(int pageSize)
        {
            throw new NotImplementedException();
        }

        public void Update(Page entity)
        {
            throw new NotImplementedException();
        }
    }
}
