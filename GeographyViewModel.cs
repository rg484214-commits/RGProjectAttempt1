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
        private GeographyData? _geographyData;

        //backing fields for properties
        private bool _isLoading;
        private string _monkeyTitle;

        //URL constant
        private const string GeographyUrl = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";

        //temporarily making a collection of countries? we'll see how this works out
        private ObservableCollection<GeographyData> _countries = new();

        //events
        //implementing propertychanged to make sure that data binded properties will update visually
        public event PropertyChangedEventHandler? PropertyChanged;

        //commands
        public Command LoadGeographyDataCommand { get; }

        //base constructor
        public GeographyViewModel()
        {
            LoadGeographyDataCommand = new Command(async () => await DownloadGeographyData(GeographyUrl));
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
        public string MonkeyTitle
        {
            get => _monkeyTitle;
            set
            {
                if (_monkeyTitle != value)
                {
                    _monkeyTitle = value;
                    OnPropertyChanged();
                }
            }
        }
        //methods to check if we're loading the information from the web api the first time
        public bool IsLoading
        {

            get => _isLoading;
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
        public bool IsNotBusy => !IsNotBusy;

        //Downloading and restructuring API
        public async Task DownloadGeographyData(string GeographyUrl)
        {
            IsLoading = true;
            string ErrorMessage = "";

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
                ErrorMessage = ex.Message;
                return;
            }
            finally
            {
                // Finally ALWAYS runs after the others
                IsLoading = false;
            }
        }


        //implementing Property handler for updates
        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
