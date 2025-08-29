using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace WPF_WeatherApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void btnGetWeather_Click(object sender, RoutedEventArgs e)
        {
            string city = txtCity.Text.Trim();
            if (string.IsNullOrEmpty(city))
            {
                txtResult.Text = "Please enter a city name.";
                return;
            }

            string apiKey = "a985732347957fa5a80ba3f5bcb3b04c"; 
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string response = await client.GetStringAsync(url);
                    var json = JsonSerializer.Deserialize<JsonElement>(response);

                    string weather = json.GetProperty("weather")[0].GetProperty("description").GetString();
                    double temp = json.GetProperty("main").GetProperty("temp").GetDouble();
                    double humidity = json.GetProperty("main").GetProperty("humidity").GetDouble();

                    txtResult.Text = $"Weather in {city}: {weather}\nTemperature: {temp}°C\nHumidity: {humidity}%";
                }
                catch
                {
                    txtResult.Text = "Error fetching weather. Check city name or API key.";
                }
            }
        }
    }
}