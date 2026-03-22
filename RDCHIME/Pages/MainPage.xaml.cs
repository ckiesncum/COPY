using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using MauiPageFullScreen;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics.Text;
using Plugin.Maui.Calendar.Models;
using RDCHIME.Models;
using RDCHIME.Pages;
using RDCHIME.Services;
using Supabase.Gotrue;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;        
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;


namespace RDCHIME
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {

        //Binding for posts
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<PostDetailModel> posts;
       
        public ObservableCollection<PostDetailModel> Posts
        {
            get { return posts; }
            set { posts = value; OnPropertyChanged(nameof(Posts));
            }
        }

        // calendar viewmodel reference
        private CalendarViewModel? _calendarViewModel;

        // carousel
        private readonly Supabase.Client _client;
        List<ImageViewModel> IMAGE_URL = new List<ImageViewModel>();  
        public int CURRENT_IMAGE_INDEX = 0;

        
        public MainPage()
        {
            BindingContext = this;
            InitializeComponent();
            
            Loaded += MainPage_Loaded;
            // Provide a ViewModel for the calendar header binding
            var calVm = new RDCHIME.Models.CalendarViewModel
            {
                HeaderMonth = DateTime.Now.ToString("MMMM")
            };

            calendar.BindingContext = calVm;           
            _calendarViewModel = calVm;
            calendar.PropertyChanged += Calendar_PropertyChanged;

            

        }

        private void MainPage_Loaded(object? sender, EventArgs e)
        {
            videoElement.Play();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            Controls.FullScreen();
            var FirestoreService = new FirestoreService();
            //try
            //{
            //   // await RetrieveActivities();
            //}catch (Exception ex)
            //{

            //}


            // Set the calendar's shown date to the current month
            DateTime current = DateTime.Now;
            calendar.ShownDate = current.Date;

            calendar.HeaderSectionTemplate = new DataTemplate(() =>
            {
                var headerLabel = new Label
                {
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromRgb(41, 58, 76),
                    FontFamily = "MontserratRegular",
                    FontSize = 20,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                };
                // Bind to the Calendar's BindingContext.HeaderMonth property
                headerLabel.SetBinding(Label.TextProperty, new Binding("HeaderMonth", source: calendar.BindingContext));
                return headerLabel;
            });

            UpdateCalendarHeader(calendar);


            // get posts
            try
            {
                await PostShow(FirestoreService);      
            }
            catch (Exception ex)
            {

            }


            //getimages and carousel





        }

        private async Task PostShow(FirestoreService firestore)
        {

            Posts = new ObservableCollection<PostDetailModel>();

            var POST_DATA = await firestore.GetPost();

            foreach (var item in POST_DATA)
            {
                item.postDate = item.postDate.ToLocalTime();
                Posts.Add(item);
            }
        }

        public async Task RetrieveActivities()
        {
            
            var response = await 
                _client
                .From<EventModel>()
                .Order("Date", Supabase.Postgrest.Constants.Ordering.Ascending)
                .Get();

            bool TODAY_EVENT = false;
            bool UPCOMING_EVENT = false;
            List<EventModel> UpcomingEvents = new List<EventModel>();
            List<EventModel> TodayEvents = new List<EventModel>();

            foreach (var Events in response.Models)
            {

                if (Events.Date.Date == DateTime.Now.Date)
                {
                    TodayEvents.Add(Events);
                    TODAY_EVENT = true;
                }

                if (Events.Date.Date > DateTime.Now.Date)
                {
                    Events.ActivityName = Events.ActivityName + $" ({Events.Date.Date.ToString("MMM dd")})" ;
                    UpcomingEvents.Add(Events);
                    UPCOMING_EVENT = true;
                }
            }


            if (TODAY_EVENT == false)
            {
               
                TodayList.IsVisible = false;
                TodayTitle.IsVisible = false;
            }
            else
            {
                TodayList.ItemsSource = TodayEvents;
            }

            if (UPCOMING_EVENT == false)
            {
                UpcomingList.IsVisible = false;
                UpcomingTitle.IsVisible = false;
            }
            else
            {
                UpcomingList.ItemsSource = UpcomingEvents;
            }

                

        }


        private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            
            await Navigation.PushAsync(new PostForm(), true);
            
        }
        private void Calendar_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (sender is Microsoft.Maui.Controls.View view && _calendarViewModel != null)
            {
                if (e.PropertyName == "VisibleDates" || e.PropertyName == "SelectedDate")
                {
                    UpdateCalendarHeader(view);
                }
            }
        }

        private void UpdateCalendarHeader(Microsoft.Maui.Controls.View calendarView)
        {
            if (_calendarViewModel == null) return;

            try
            {
                
                var selectedDateProp = calendarView.GetType().GetProperty("SelectedDate");
                if (selectedDateProp != null)
                {
                    var val = selectedDateProp.GetValue(calendarView);
                    if (val is DateTime dt)
                    {
                        _calendarViewModel.HeaderMonth = dt.ToString("MMMM");
                       
                        return;
                    }
                }

                
                _calendarViewModel.HeaderMonth = DateTime.Now.ToString("MMMM");
            }
            catch
            {
                
            }
        }

      
    };
}
