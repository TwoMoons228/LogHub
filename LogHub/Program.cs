using System.Text;
using LogHub.Legacy;

Console.OutputEncoding = Encoding.UTF8;

string configPath = args.Length > 0 ? args[0] : "config.txt";

ILogModule module = new LogProcessingModule();
module.Init(configPath);
module.Process();
module.Flush();

