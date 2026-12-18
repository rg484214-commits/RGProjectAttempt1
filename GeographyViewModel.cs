using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Web;

namespace RGProjectAttempt1
{
    class GeographyViewModel : INotifyPropertyChanged
    {
        //private fields
        private GeographyData? _geographyData;
        private HttpClient _httpClient;

        //events

        //base constructor
        public GeographyViewModel()
        {
            _httpClient = new HttpClient();

            
        }


        //implementing Property handler for updates
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
