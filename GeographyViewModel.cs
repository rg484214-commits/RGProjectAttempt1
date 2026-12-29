using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Web;

namespace RGProjectAttempt1
{
    class GeographyViewModel : INotifyPropertyChanged
    {
        //private fields
        private GeographyData? _geographyData; //this one's for general usage
        private GeographyData _selectedCountry; //this one's for navigation to the details page for more expanded info

        //backing fields for properties
        private bool _isLoading = false;
        private string _errorMessage = "";
        //private string _mapTitle;

        //URL constant
        private const string GeographyUrl = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";

        //temporarily making a collection of countries? we'll see how this works out
        private ObservableCollection<GeographyData> _countries = new();

        //events
        //implementing propertychanged to make sure that data binded properties will update visually
        public event PropertyChangedEventHandler? PropertyChanged;

        //commands
        public Command LoadGeographyDataCommand { get; }
        public Command<string> SortByAttributeCommand { get; }

        //base constructor
        public GeographyViewModel()
        {
            LoadGeographyDataCommand = new Command(async () => await DownloadGeographyData(GeographyUrl));
            SortByAttributeCommand = new Command<string>(SortByAttribute);
        }

        //useful properties
        public ObservableCollection<GeographyData> Countries
        {
            get => _countries;
            set
            {
                if (_countries != value)
                {
                    _countries = value;
                    OnPropertyChanged();
                }
            }
        }


        //methods to check if we're loading the information from the web api the first time
        public bool IsLoading
        {
            get => _isLoading;
            //sets only if there's something to actually change, does nothing otherwise
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsNotBusy));
                }
            }
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        //getter and setter for selecting a specific country for usage in detailspage
        public GeographyData SelectedCountry
        {
            get => _selectedCountry;
            set
            {
                if (_selectedCountry != value)
                {
                    _selectedCountry = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsNotBusy => !IsNotBusy;

        //Downloading and restructuring API
        public async Task DownloadGeographyData(string GeographyUrl)
        {
            IsLoading = true;

            try
            {
                string fileName = Path.Combine(FileSystem.Current.AppDataDirectory, $"GeographyData.json"); //return here later for later additions

                if (File.Exists(fileName))
                {
                    string text = await File.ReadAllTextAsync(fileName);
                    Countries = JsonSerializer.Deserialize<ObservableCollection<GeographyData>>(text);
                }
                else
                {

                    // Send an HTTP GET request using _httpClient.
                    using var response = await App.Http.GetAsync(GeographyUrl);
                    // Check that the response was successful.
                    if (response.IsSuccessStatusCode)
                    {
                        string text = await response.Content.ReadAsStringAsync();
                        Countries = JsonSerializer.Deserialize<ObservableCollection<GeographyData>>(text);
                        // Cache the file locally
                        await File.WriteAllTextAsync(fileName, text);

                    }

                }
                //IsLoaded = true;
            }
            catch (Exception ex)
            {
                //sets the errormessage to be whatever error caused it to trigger an exception in the first place
                ErrorMessage = ex.Message;
                return;
            }
            finally
            {
                //runs after all the others
                //sets IsLoading back to false because we're no longer loading if we reach the end of any version of the above
                IsLoading = false;
            }
        }

        // New collection to refresh the UI
        public void SortByAttribute(string sortBy)
        {
            switch (sortBy)
            {
                //i don't know why this isn't working!
                case "name":
                    Countries = new ObservableCollection<GeographyData>(
                        Countries.OrderBy(a => a.name.official));
                    break;
                case "region":
                    Countries = new ObservableCollection<GeographyData>(
                        Countries.OrderBy(a => a.region));
                    break;

                case "subregion":
                    Countries = new ObservableCollection<GeographyData>(
                        Countries.OrderBy(a => a.subregion));
                    break;
            }
        }

                //public string MapTitle
        //{
        //    get => _mapTitle;
        //    set
        //    {
        //        if (_mapTitle != value)
        //        {
        //            _mapTitle = value;
        //            OnPropertyChanged();
        //        }
        //    }
        //}


        //implementing Property handler for updates
        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
