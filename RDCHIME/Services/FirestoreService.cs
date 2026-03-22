using Google.Cloud.Firestore;
using RDCHIME.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RDCHIME.Services
{
    public class FirestoreService
    {
        private FirestoreDb db;
        
        private async Task SetupFirestore()
        {
            if (db == null)
            {
                var stream = await FileSystem.OpenAppPackageFileAsync("admin-sdk.json");
                var reader = new StreamReader(stream);
                var contents = reader.ReadToEnd();

                db = new FirestoreDbBuilder
                {
                    ProjectId = "rdchime-47eef",
                    JsonCredentials = contents
                }.Build();
            }
        }

        public async Task<List<PostDetailModel>> GetPost()
        {
            await SetupFirestore();
            var data = await db
                             .Collection("Post_Details")
                             .OrderByDescending("postDate")
                             .GetSnapshotAsync();
            var postModels = data.Documents
                .Select(doc =>
                {
                    var post = doc.ConvertTo<PostDetailModel>();
                    post.Id = doc.Id;
                    return post;
                }).ToList();
            return postModels;
        }
        public async Task CreatePost(PostDetailModel postmodel)
        {
            await SetupFirestore();
            await db.Collection("Post_Details").Document(postmodel.Id).SetAsync(postmodel);
        }


    }
}
