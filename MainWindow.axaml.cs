using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;
using MovieApi.Models;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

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

    private readonly string _senderMail = "parsukanton80@gmail.com";
    private string _receiverMail;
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
                
                TextBlockAddress.IsVisible = true;
                TextBlockHeader.IsVisible = true;
                TextBoxAddress.IsVisible = true;
                TextBoxHeader.IsVisible =  true;
                ButtonSendEmail.IsVisible =  true;
                Separator.IsVisible = true;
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

    private async void SendMailList(object? sender, RoutedEventArgs e)
    {
        try
        {

            _receiverMail = TextBoxAddress.Text?.Trim(); 
            
            var configurationBuilder = new ConfigurationBuilder();
            configurationBuilder.AddUserSecrets(Assembly.GetExecutingAssembly());
            var configuration = configurationBuilder.Build();
            IConfigurationSection section = configuration.GetSection("auth:gmail:password");
            string appPassword = section.Value ?? throw new InvalidOperationException("You should provide gmail password");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Your name",_senderMail));
            message.To.Add(new MailboxAddress("Receiver", _receiverMail));
            message.Subject = TextBoxHeader.Text??"";
            message.Body = new TextPart(MimeKit.Text.TextFormat.Plain)
            {
                Text = $"{_title} - {_receiverMail}"
            };
            var builder =  new BodyBuilder();
            StringBuilder sb =  new StringBuilder();
            sb.Append("<h1>Film found</h1>");
            sb.Append("<h2>Film Information</h2>");
            sb.Append("<ol>");
            sb.Append($"<li>{TextBoxTitle.Text}</li>");
            sb.Append($"<li>{TextBoxYear.Text}</li>");
            sb.Append($"<li>{TextBoxGenre.Text}</li>");
            sb.Append($"<li>{TextBoxDirector.Text}</li>");
            sb.Append($"<li>{TextBoxRated.Text}</li>");
            sb.Append($"<li>{TextBoxRuntime.Text}</li>");
            sb.Append($"</ol>");
            builder.HtmlBody =  sb.ToString();
            builder.TextBody = "from omdbapi.com";
            if (Poster.Source is Avalonia.Media.Imaging.Bitmap bitmap)
            {
             
                var memoryStream = new MemoryStream();
    
                
                bitmap.Save(memoryStream); 
                memoryStream.Position = 0; 
                
                await builder.Attachments.AddAsync("poster.png", memoryStream, new ContentType("image", "png"));
            }

            message.Body = builder.ToMessageBody();
            using var smtpClient = new SmtpClient();
            await smtpClient.ConnectAsync("smtp.gmail.com", 465, MailKit.Security.SecureSocketOptions.SslOnConnect);
            await smtpClient.AuthenticateAsync(_senderMail, appPassword);
            await smtpClient.SendAsync(message);
            Console.WriteLine("Sending mail...");
            await smtpClient.DisconnectAsync(true);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            throw;
        }
    }
}