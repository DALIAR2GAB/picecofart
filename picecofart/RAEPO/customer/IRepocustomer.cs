using picecofart.DTO;

namespace picecofart.RAEPO.customer
{
    public interface IRepocustomer
    {
        public void AddCustomer(customerdto customer);
        public void Addcustonerwithall(customerdto2 dto);
        public List<customerdto2> getbyid(int id);


    }
}
