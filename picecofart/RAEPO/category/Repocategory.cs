using picecofart.Data;
using picecofart.DTO;

namespace picecofart.RAEPO.category
{
    public class Repocategory : IRepocategory
    {
        private readonly AppDbContext _context;

        public Repocategory(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void Addcategory(categorydto2 dto)
        {
            Models.Category category = new Models.Category
            {
                CategoryName = dto.CategoryName,
                artpieces = dto.artpieces.Select(x => new Models.artpiece
                {
                    artpiecedescription = x.artpiecedescription,
                    artpieceprice = x.artpieceprice,
                    artpiecetitle = x.artpiecetitle,
                    customerId = x.customerId,

                }).ToList(),
            };
            _context.categories.Add(category);
            _context.SaveChanges();
        }


        public List<categorydto2> getall()
        {
            var res = _context.categories.Select(x => new categorydto2
            {
                CategoryName = x.CategoryName,
                artpieces = x.artpieces.Select(x => new artpicecdto
                {
                    artpiecedescription = x.artpiecedescription,
                    artpieceprice = x.artpieceprice,
                    artpiecetitle = x.artpiecetitle,
                    customerId = x.customerId,


                }).ToList(),
            }).ToList();

            return res;

        }

        public bool updatecategory(categorydto2 dto, int id)
        {
            var res = _context.categories.FirstOrDefault(x => x.CategoryId == id);
            if (res == null)
            {
                return false;
            }
            res.CategoryName = dto.CategoryName;
            res.artpieces = dto.artpieces.Select(x => new Models.artpiece
            {
                artpiecedescription = x.artpiecedescription,
                artpieceprice = x.artpieceprice,
                artpiecetitle = x.artpiecetitle,
                customerId = x.customerId,


            }).ToList();
            return true;
        }


        public bool deltebyid(int id)
        {
            var res = _context.categories.FirstOrDefault(x => x.CategoryId == id);
            if (res == null)
            {
                return false;
            }
            _context.categories.Remove(res);
            _context.SaveChanges();
            return true;
        }
    }

}
