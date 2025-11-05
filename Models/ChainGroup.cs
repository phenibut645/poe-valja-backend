using System.ComponentModel.DataAnnotations;

namespace poe_valja.Models
{
    public class ChainGroup
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = "";

        public List<Chain> Chains { get; set; } = new();
    }
}
