using DesafioPOO.Models;

Console.WriteLine("Testando Nokia:");
Smartphone nokia = new Nokia(numero: "11999999999", modelo: "Nokia 3310", imei: "111111111111111", memoria: 64);
nokia.Ligar();
nokia.InstalarAplicativo("WhatsApp");

Console.WriteLine("\nTestando iPhone:");
Smartphone iphone = new Iphone(numero: "11888888888", modelo: "iPhone 14", imei: "222222222222222", memoria: 128);
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Instagram");
