using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using RDCHIME.Models;
using System.Diagnostics;
using CloudinaryDotNet.Core;
using Microsoft.UI.Xaml;
namespace RDCHIME.Pages;

public partial class Assessment : ContentPage
{
	public ObservableCollection<ApplicationModel> ApplicationList { get; set; } = new();
	public List<ApplicationModel> Application = new List<ApplicationModel>();
	public Command RowTapped { get; set; }

	public Assessment()
	{

		
		BindingContext = this;
		InitializeComponent();


	}
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await LoadTable();
	}
	
	public async Task LoadTable()
	{
		if (Application.Count == 0)
		{

            Application.Add(new ApplicationModel("1213", "dasd", "toffu", "male", "renewal", "student",
                                                        "URS", "11-11-20"));

            Application.Add(new ApplicationModel("1213", "dasd", "toffee", "male", "renewal", "student",
                                                        "URS", "11-11-20"));
            Application.Add(new ApplicationModel("1213", "dasd", "kristoff", "male", "renewal", "student",
                                                        "URS", "11-11-20"));
		}
		ApplicationList = new ObservableCollection<ApplicationModel>(Application);
		ApplicationTable.ItemsSource = ApplicationList;

	}

	private async void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
	{

		string searchValue = e.NewTextValue;
		Debug.WriteLine(searchValue);
		List<ApplicationModel> TEMPORARY_APPLICATION_LIST = new List<ApplicationModel>();
		

		foreach (var item in Application)
		{
			if (item.fullname.Contains(searchValue))
			{
				TEMPORARY_APPLICATION_LIST.Add(item);
			}
		}


        
        if (TEMPORARY_APPLICATION_LIST.Count > 0)
		{

			ApplicationList = new ObservableCollection<ApplicationModel>(TEMPORARY_APPLICATION_LIST);
			ApplicationTable.ItemsSource = ApplicationList;
		}

		if (searchValue == "")
		{
            ApplicationList = new ObservableCollection<ApplicationModel>(Application);
		    ApplicationTable.ItemsSource = ApplicationList;

		}
	}

    private void ApplicationTable_ItemSelected(object sender, SelectionChangedEventArgs e)
    {
		var selected = ApplicationTable.SelectedItem as ApplicationModel;
		
    }
}