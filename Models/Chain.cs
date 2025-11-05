using System.ComponentModel.DataAnnotations;

namespace poe_valja.Models
{
    public class Chain
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = "";

        public int? GroupId { get; set; }
        public ChainGroup? Group { get; set; }

        public List<Store> Stores { get; set; } = new();
    }
}
