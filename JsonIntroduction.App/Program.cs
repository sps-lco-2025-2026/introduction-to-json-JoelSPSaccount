using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Net;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using System.Windows.Forms;
using OxyPlot.WindowsForms;

// JSON BASICS - from a string 
// A JSON file starts with either
// - a square bracket, indicating a list,
// - or a curly bracket, indicating a dictionary or object
string json = @"{""key1"":""value1"",""key2"":""value2""}";

// a curly bracket could just be a simple collection matching keys to values, both strings 
IDictionary<string, string> values = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

foreach (string k in values.Keys)
    Console.WriteLine($"{k}: {values[k]}");


// step two - a dictionary from a text file 
// if the JSON isn't just as simple as string-string we can parse it with the JObject.Parse method 
// and convert with the ToObject types 
JObject o1 = JObject.Parse(File.ReadAllText(@"data.json"));
Debug.Assert("json" == o1["name"].ToObject<string>());
Debug.Assert(o1["entry"].ToObject<bool>());
Debug.Assert(7 == o1["value"].ToObject<int>());

PressAKey();

// step - automatically unpack an object from a json dictionary 
// e.g. https://www.newtonsoft.com/json/help/html/DeserializeObject.htm 
string json2 = @"{
'Email': 'james@example.com',
'Active': true,
'CreatedDate': '2021-01-20T00:00:00Z',
'Roles': [
    'User',
    'Admin'
]
}";

// if all the keys map to an object that already exists (note that these need to have public setters) 
// this is safest when we control the JSON, so we are confident that it won't change 
Account account = JsonConvert.DeserializeObject<Account>(json2);

Console.WriteLine(account.Email);

Account a2 = new Account("a@b.com", false, DateTime.UtcNow, new List<string>{"User"});
string j3 = JsonConvert.SerializeObject(a2);
Console.WriteLine(j3);

PressAKey();

string msg = "Downloading Data";

Console.Write(msg);
// step four - downloading data from a web URI
// For examples, this JSON example is a list of objects.
// If you click on the list you'll see that it is actually a list with two items, the first item is an object, the second actually another list 
string jsonDownload;
using(var wc = new WebClient())
{
    jsonDownload = wc.DownloadString("https://api.worldbank.org/v2/countries/USA/indicators/NY.GDP.MKTP.CD?per_page=5000&format=json");
}
Console.Write($"\r{"".PadLeft(msg.Length+1, ' ')}\r");

// because it's an object we can parse it with JArray - this will return a collection. 
// Using the dynamic keyword allows us to wave our hands a little.
dynamic j = JArray.Parse(jsonDownload);

// so we ignore the first item and the second item is assumed to be a list. 
// we choose to use dynamic because the underlying JSON is too complex (or liable to change) 
// unless something has gone wrong, let's grab the second item from the list and treat it like a collection 
dynamic l = j[1];
Console.WriteLine($"{l.Count} years of data");

// the dynamic allows us to make assumptions about the properties on the object. 
foreach(dynamic row in l)
{
    // note that we can treat row like a dictionary, with [], or as an object, with .property 
    Console.WriteLine($"{row["date"]}: {row.countryiso3code}: ${row.value / 1000000000:F3}bn");
}

PressAKey();
//Link for tesla stock values: 
//https://www.alphavantage.co/query?function=TIME_SERIES_DAILY&symbol=TSLA&apikey=API_KEY

// Get api key from alpha vantage before running code:
Console.WriteLine("Enter alpha vantage api key: ");
string apikey = Console.ReadLine(); 

using(WebClient wc = new WebClient())
{
    jsonDownload = wc.DownloadString($"https://www.alphavantage.co/query?function=TIME_SERIES_DAILY&symbol=TSLA&apikey={apikey}");
}
Console.Write($"\r{"".PadLeft(msg.Length+1, ' ')}\r");
dynamic J = JObject.Parse(jsonDownload);

if (J["Time Series (Daily)"] == null)
{
    Console.WriteLine("No data returned from API.");

    if (J["Note"] != null)
        Console.WriteLine("Note: " + J["Note"]);

    if (J["Error Message"] != null)
        Console.WriteLine("Error: " + J["Error Message"]);

    return;
}

dynamic Series = J["Time Series (Daily)"];
Console.WriteLine($"{Series.Count} days of data");

// Define Graph elements
PlotModel model = new PlotModel { Title = "TSLA Prices" };

LineSeries highSeries = new LineSeries { Title = "High Price", StrokeThickness = 2 };
LineSeries lowSeries = new LineSeries { Title = "Low Price", StrokeThickness = 2 };

List<DataPoint> HighPoints = new List<DataPoint>();
List<DataPoint> LowPoints = new List<DataPoint>();

foreach(dynamic day in Series)
{
    string date = day.Name;
    // only plots daily 'high' values
    double high = double.Parse((string)day.Value["2. high"]);
    double low = double.Parse((string)day.Value["3. low"]);
    HighPoints.Add(new DataPoint(DateTimeAxis.ToDouble(DateTime.Parse(date)), high));
    LowPoints.Add(new DataPoint(DateTimeAxis.ToDouble(DateTime.Parse(date)), low));
}

//HighPoints = HighPoints.OrderBy(p => p.X).ToList();

highSeries.Points.AddRange(HighPoints);
lowSeries.Points.AddRange(LowPoints);
model.Series.Add(highSeries);
model.Series.Add(lowSeries);

// Axes
model.Axes.Add(new DateTimeAxis
{
    Position = AxisPosition.Bottom,
    StringFormat = "yyyy-MM-dd",
    Title = "Date"
});

model.Axes.Add(new LinearAxis
{
    Position = AxisPosition.Left,
    Title = "Price"
});

//Plot graph
Application.EnableVisualStyles();

Form form = new Form
{
    Width = 800,
    Height = 600
};

PlotView plotView = new PlotView
{
    Dock = DockStyle.Fill,
    Model = model
};

form.Controls.Add(plotView);

Application.Run(form);

// and relax


void PressAKey()
{
    Console.WriteLine("\nPress a key");
    Console.Read();
}

public class Account
{
    string _email;
    bool _active;
    DateTime _created;
    IList<string> _roles;

    public string Email { get => _email; set => _email = value; }
    public bool Active { get => _active; set => _active = value; }
    public DateTime CreatedDate { get => _created; set => _created = value; }
    public IList<string> Roles { get => _roles; set => _roles = value; }

    public Account(string e, bool a, DateTime c, IList<string> r)
    {
        _email = e;
        _active = a;
        _created = c;
        _roles = r;
    }
}
