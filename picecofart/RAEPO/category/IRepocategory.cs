using picecofart.DTO;

namespace picecofart.RAEPO.category
{
    public interface IRepocategory
    {
        public void Addcategory(categorydto2 dto);
        public List<categorydto2> getall();
        public bool updatecategory(categorydto2 dto, int id);

        public bool deltebyid(int id);

    }
}
