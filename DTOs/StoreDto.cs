namespace poe_valja.DTOs
{
    public class StoreDto
    {
        public int Id { get; set; }
        public int ChainId { get; set; }
        public string Name { get; set; } = "";
        public string ChainName { get; set; } = "";
        public string OpenTime { get; set; } = "";
        public string CloseTime { get; set; } = "";
        public int Visits { get; set; }
    }
}
