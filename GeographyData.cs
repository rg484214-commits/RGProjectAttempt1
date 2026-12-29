using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RGProjectAttempt1
{
    public class GeographyData
    {
        //GeographyData myDeserializedClass = JsonSerializer.Deserialize<List<GeographyData>>(myDeserializedClass);
        public string cca2 { get; set; }
        public string cca3 { get; set; }
        public Name name { get; set; }
        public List<string> capital { get; set; }
        public string region { get; set; }
        public string subregion { get; set; }
        public int population { get; set; }
        public double area { get; set; }
        public Flags flags { get; set; }
        public List<string> languages { get; set; }
        public List<Currency> currencies { get; set; }
        public List<string> borders { get; set; }
        public List<string> continents { get; set; }
        public List<double> latlng { get; set; }
        public bool landlocked { get; set; }
        public bool sovereign { get; set; }
        public bool unMember { get; set; }

    }
}
