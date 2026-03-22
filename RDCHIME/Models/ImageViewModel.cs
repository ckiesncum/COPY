using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;



namespace RDCHIME.Models
{
    [Table("imagedata")]
    class ImageViewModel : BaseModel
    {

        [PrimaryKey("url")]
        public String url { get; set; }
    }
}
