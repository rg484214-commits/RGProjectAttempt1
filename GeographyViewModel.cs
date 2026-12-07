using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel;
using System.Text.Json;
using System.Web;

namespace RGProjectAttempt1
{
    class GeographyViewModel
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
    }
}
