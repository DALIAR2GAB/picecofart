using picecofart.Data;
using picecofart.DTO;

namespace picecofart.RAEPO.picecofart
{
    public class Repopiceceofart : IRepopicecofart
    {
        private readonly AppDbContext _context;
        public Repopiceceofart(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void Addpicecofart(artpicecdto dto)
        {
            Models.artpiece add = new Models.artpiece
            {
                artpiecedescription = dto.artpiecedescription,
                artpieceprice= dto.artpieceprice,
                artpiecetitle= dto.artpiecetitle,
                customerId=dto.customerId,
                
            };
            _context.artpieces.Add(add);
            _context.SaveChanges();
        }
    }
}
