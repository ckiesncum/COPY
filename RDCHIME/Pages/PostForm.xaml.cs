using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Google.Cloud.Firestore.V1;
using RDCHIME.Models;
using RDCHIME.Services;
using Supabase.Interfaces;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace RDCHIME.Pages;

public partial class PostForm : ContentPage
{
    public FileResult result;
    public Cloudinary cloudinary;
    public ImageUploadParams uploadParams;

    PostDetailModel postmodel = new PostDetailModel();
    bool imageSelected = false;
    public PostForm()
	{
		InitializeComponent();

        var account = new Account(
             "ddtwwht4e",
             "327198719326259",
             "QATD46UUEMTwWNqydNHaDmFYA4U"
            );
        cloudinary = new Cloudinary(account);

    }
    private async void ImageButton_Clicked(object sender, EventArgs e)
    {
		await Navigation.PopAsync();
    }

    private async void ImageButton_Clicked_1(object sender, EventArgs e)
    {
        
        result = await MediaPicker.PickPhotoAsync();

        

        if (result != null)
        {
            imageSelected = true;
            PostImage.Source = ImageSource.FromFile(result.FullPath);
            PostImage.HeightRequest = 200;
        }
           

    }

    private async void Button_Clicked(object sender, EventArgs e)
    {

        var firestoreService = new FirestoreService();

        if ((PostContent.Text == null || PostContent.Text == "") && !imageSelected)
        {
            DisplayAlert("Post", "Please enter a message or select a picture", "OK");
            return;
        }

        //initialize progressbar
        ProgressBorder.IsVisible = true;
        progressBar.Progress = 0;

        //disable click event
        PostContent.IsEnabled = false;
        PostImage.IsEnabled = false;
        uploadPost.IsEnabled = false;
        backButton.IsEnabled = false;

        DateTime currentDate = DateTime.UtcNow;
        try
        {
            await progressBar.ProgressTo(1, 2000, Easing.Linear);

            postmodel.postDescription = PostContent.Text;
            postmodel.postDate = currentDate;
            postmodel.Id = Guid.NewGuid().ToString();
            if (result != null)
            {
                using var stream = await result.OpenReadAsync();

                uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(result.FileName, stream),
                    PublicId = $"Home/post_pictures/{result.FileName}"
                };

                var uploadResult = await cloudinary.UploadAsync(uploadParams);

                string imageUrl = uploadResult?.SecureUrl?.ToString();
                postmodel.postImage = imageUrl;
            }

            await firestoreService.CreatePost(postmodel);
            await DisplayAlert("Post", "Post uploaded successfully", "OK");
            await Navigation.PopAsync();

        }
        catch (Exception ex) 
        {
            ProgressBorder.IsVisible = false;
            PostContent.IsEnabled = true;
            PostImage.IsEnabled = true;
            uploadPost.IsEnabled = true;
            backButton.IsEnabled = true;
            await DisplayAlert("Post error", "An error occurred during uploading. " + ex, "OK");
            return;
        }



    }
}