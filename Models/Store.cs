using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace poe_valja.Models
{
    public class Store
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Column(TypeName = "time")]
        public TimeSpan OpenTime { get; set; }

        [Column(TypeName = "time")]
        public TimeSpan CloseTime { get; set; }

        public int Visits { get; set; } = 0;

        public int? ChainId { get; set; }
        public Chain? Chain { get; set; }

        public bool IsOpenAt(TimeSpan time)
        {
            if (OpenTime == CloseTime)
            {
                return true;
            }

            if (OpenTime < CloseTime)
            {
                return time >= OpenTime && time < CloseTime;
            }
            else
            {
                return time >= OpenTime || time < CloseTime;
            }
        }

        public void Visit() => Visits++;
    }
}
