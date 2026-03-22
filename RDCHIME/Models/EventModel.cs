using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;

namespace RDCHIME.Models
{
    [Table("Schedule")]
    public class EventModel :BaseModel
    {
        [Column("Date")]
        public DateTime Date { get; set; }
        [Column("Name")]
        public string ActivityName { get; set; }
       
        


        
        
    }
}