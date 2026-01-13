using NAudio.Wave;
using System.Media;
using Newtonsoft.Json;
using System.Text;


string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
string chatfile = string.Format("{0}\\Entropia Universe\\chat.log", documents);
string configsfile = string.Format("{0}\\Entropia Universe\\configs.json", documents);
string sound = string.Format("{0}\\Entropia Universe\\sound.wav", documents);
int count = 0;
//string[] usersHofs = "ze gatofias gato,Devil LIKE Angel,Brighter Sunrise Sunshine,Nuno BlindSnake Moiteiro".Split(',');
//string globalTabName = "[Globals]";


string configsfileText = File.ReadAllText(configsfile);
dynamic configsfileObj = JsonConvert.DeserializeObject<dynamic>(configsfileText);
string[][] configArrayGlobals = configsfileObj.configArrayGlobals.ToObject<string[][]>();
string[][] configArrayTrade = configsfileObj.configArrayTrade.ToObject<string[][]>();

Dictionary<string, bool> keyValuePairs = new Dictionary<string, bool>();

string[] rows = ReadAllLinesNonBlocking(chatfile).ToArray();

foreach (string row in rows)
    if (!keyValuePairs.ContainsKey(row))
        keyValuePairs.Add(row, true);


Console.WriteLine("-----------------------------------------------------------");
Console.WriteLine("-----------------------------------------------------------");
Console.WriteLine("-----------------------------------------------------------");
playSound(sound);

while (true)
{
    rows = ReadAllLinesNonBlocking(chatfile).ToArray();
    foreach (string row in rows)
    {
        if (!keyValuePairs.ContainsKey(row))
        {
            if (!string.IsNullOrEmpty(row) && configArrayGlobals.Any(x => x.All(y => row.ToLower().Contains(y.ToLower()))))
            {
                Console.WriteLine(row);
                playSound(sound);
                if (count > 0)
                {
                    playSound(sound);
                    //addMsgToDiscord(row);
                }
            }
            if (!string.IsNullOrEmpty(row) && configArrayTrade.Any(x => x.All(y => row.ToLower().Contains(y.ToLower()))))
            {
                Console.WriteLine(row);
                playSound(sound);
            }

            keyValuePairs.Add(row, true);
        }
    }

    Thread.Sleep(1000);
}


static void playSound(string sound)
{
    using (SoundPlayer player = new SoundPlayer(sound))
    {
        player.PlaySync();
    }
}

static void playHofSound()
{
    using (var audioFile = new AudioFileReader("hof.wav"))
    using (var outputDevice = new WaveOutEvent())
    {
        outputDevice.Init(audioFile);
        outputDevice.Play();
    }
}


static void playHofSound2()
{
    using (SoundPlayer player = new SoundPlayer("hof.wav"))
    {
        player.PlaySync();
    }
}

static void addMsgToDiscord(string text)
{
    var webhookUrl = "https://discord.com/api/webhooks/1295692797487353857/cb9jcJWXFWTtOtCZQ3YY-sOpFWdwwbqBXRs9yIWq7Kdf0HooB22N1rC6CzmbLR0uSLx7";

    using (var client = new HttpClient())
    {
        var json = "{\"content\": \"" + text + "\"}";
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = client.PostAsync(webhookUrl, content).Result;
    }
}

static IEnumerable<string> ReadAllLinesNonBlocking(string filePath)
{
    using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
    using (var reader = new StreamReader(fileStream))
    {
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            yield return line;
        }
    }
}




