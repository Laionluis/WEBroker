using OrderAccumulator;
using System.Threading;

var server = new FixServer();
await server.StartAsync();
Console.WriteLine("OrderAccumulator started. Listening for orders...");
await Task.Delay(Timeout.Infinite);
