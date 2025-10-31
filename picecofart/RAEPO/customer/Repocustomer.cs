using Microsoft.AspNetCore.Http.HttpResults;
using picecofart.Data;
using picecofart.DTO;

namespace picecofart.RAEPO.customer
{
    public class Repocustomer : IRepocustomer
    {
        private readonly AppDbContext _context;
        public Repocustomer(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public void AddCustomer(customerdto customer)
        {
            Models.customer add = new Models.customer
            {
                customeremail = customer.customeremail,
                customername = customer.customername,
                
            };
            _context.customers.Add(add);
            _context.SaveChanges();
        }

        public void Addcustonerwithall(customerdto2 dto)
        {
            Models.customer add = new Models.customer
            {
                customeremail = dto.customeremail,
                customername = dto.customername,    
                artpieces=dto.artpieces.Select(x=>new Models.artpiece
                {
                    artpiecedescription = x.artpiecedescription,
                    artpieceprice = x.artpieceprice,
                    artpiecetitle = x.artpiecetitle,
                    
                }).ToList(),
                loyaltyCards=dto.loyaltyCards.Select(x=>new Models.LoyaltyCard
                {
                    LoyaltyCardbalance = x.LoyaltyCardbalance,
                    LoyaltyCardcardNumber=x.LoyaltyCardcardNumber,
                    
                }).ToList(),
            };
            _context.customers.Add(add);
            _context.SaveChanges();
        }

        public List<customerdto2> getbyid(int id)
        {
            var res = _context.customers.Where(x => x.customerId == id).Select(x => new customerdto2
            {
                customername = x.customername,
                customeremail = x.customeremail,
                artpieces = x.artpieces.Select(x => new artpicecdto
                {
                    artpiecedescription = x.artpiecedescription,
                    artpieceprice = x.artpieceprice,
                    artpiecetitle = x.artpiecetitle,
                    customerId = x.customerId,
                }).ToList(),
                loyaltyCards=x.loyaltyCards.Select(x=>new loyaltycarddto
                {
                    customerId = x.customerId,
                    LoyaltyCardbalance  =x.LoyaltyCardbalance,
                    LoyaltyCardcardNumber = x.LoyaltyCardcardNumber,
                }).ToList(),
            }).ToList();
            if(res == null || res.Count == 0)
            {
                throw new Exception("Customer not found");
            }
            return res;
        }
    }
}
