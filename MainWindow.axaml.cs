using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using MovieApi.Models;

namespace MovieApi;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private const string ApiKey = "b839769a";
    private static readonly HttpClient Client = new HttpClient
    {
        BaseAddress = new Uri("https://www.omdbapi.com")
    };

    private string _title;

    private async Task MovieRequest()
    {
        try
        {
            HttpResponseMessage responseMessage = await Client.GetAsync($"/?apikey={ApiKey}&t={_title}");
           
            responseMessage.EnsureSuccessStatusCode();
            var parsed =  await responseMessage.Content.ReadFromJsonAsync<Example>();
            var stream = await Client.GetAsync(parsed.Poster);
            Poster.Source = new Bitmap(stream.Content.ReadAsStream());
            await Dispatcher.InvokeAsync(() =>
            {
                TextBoxYear.Text = parsed.Year;
                TextBoxDirector.Text = parsed.Director;
                TextBoxGenre.Text = parsed.Genre;
                TextBoxRated.Text = parsed.Rated;
                TextBoxRuntime.Text = parsed.Runtime;
                TextBoxTitle.Text = parsed.Title;
                TextBoxRating.Text = parsed.imdbRating;
            });

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private void FindMovie(object? sender, RoutedEventArgs e)
    {
        _title = TextBoxTitle.Text ?? "";
        _ =  MovieRequest();
        
    }
}