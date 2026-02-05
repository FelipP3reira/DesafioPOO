using DesafioPOO.Models;

// Testes com a classe Nokia
Smartphone smarphoneNokia = new Nokia("123456789", "Nokia 3310", "111111111111111", 64);
smarphoneNokia.Ligar();
smarphoneNokia.ReceberLigacao();
smarphoneNokia.InstalarAplicativo("WhatsApp");

Console.WriteLine("\n");

// Testes com a classe Iphone
Smartphone smartphoneIphone = new Iphone("987654321", "iPhone 13", "222222222222222", 128);
smartphoneIphone.Ligar();
smartphoneIphone.ReceberLigacao();
smartphoneIphone.InstalarAplicativo("WhatsApp");