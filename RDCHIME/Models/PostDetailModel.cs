using Google.Cloud.Firestore;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace RDCHIME.Models
{
    [FirestoreData]
    public class PostDetailModel
    {
        [FirestoreDocumentId]
        public string Id { get; set; }
        [FirestoreProperty]
        public DateTime postDate { get; set; }

        [FirestoreProperty]
        public string postDescription { get; set; }

        [FirestoreProperty]
        public string postImage { get; set; }


  
        
    }
}
