using NAudio.Wave;
using System.Media;
using Newtonsoft.Json;

namespace EntropiaUniverseChatTailing.Forms
{
	internal static class Program
	{
		/// <summary>
		///  The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.
			ApplicationConfiguration.Initialize();
			Application.Run(new Form1());



			string chatfile = "chat.log";
			string configsfile = "configs.json";
			int count = 0;
			//string[] usersHofs = "ze gatofias gato,Devil LIKE Angel,Brighter Sunrise Sunshine,Nuno BlindSnake Moiteiro".Split(',');
			//string globalTabName = "[Globals]";


			string[][] configArray = null;

			string configsfileText = File.ReadAllText(configsfile);
			dynamic configsfileObj = JsonConvert.DeserializeObject<dynamic>(configsfileText);
			configArray = configsfileObj.configarray.ToObject<string[][]>();


			while (true)
			{
				if (File.Exists(chatfile))
				{
					string[] rows = File.ReadAllLines(chatfile);
					if (true || count != 0)
					{
						if (count > 0)
							rows = rows.Skip(count).ToArray();

						foreach (string row in rows)
						{
							if (!string.IsNullOrEmpty(row) && configArray.Any(x => x.All(y => row.Contains(y))))
							//if (row.Contains(globalTabName) && usersHofs.Any(x => row.Contains(x)))
							{
								Console.WriteLine(row);
							}
						}

						if (count == 0)
						{
							Console.WriteLine("-----------------------------------------------------------");
							Console.WriteLine("-----------------------------------------------------------");
							Console.WriteLine("-----------------------------------------------------------");
						}
					}

					count += rows.Length;
				}
				else
				{
					Console.WriteLine("chat.log not find.");
				}


				Thread.Sleep(1000);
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


	}
}