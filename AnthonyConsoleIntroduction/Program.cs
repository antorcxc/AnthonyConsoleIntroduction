//using System;

bool active = true;

while (active)
{
    try
    {
        Console.WriteLine("Hey everyone, I'm Anthony");

        Console.WriteLine("1- Who exactly are you?," +
                          " 2- What is your relation with programming?," +
                          " 3- Is there anything you would like to change?,"+
                          "4- Who are your favorite artist?" +
                          "5- What songs are your favorite?");

        var option = Convert.ToInt32(Console.ReadLine());

        switch (option)
        {
            case 1:
                Console.WriteLine("Well I'm a young boy that loves videogames, music, videogames, tech and other topics. I am introvert, so i don't socialize very often");
                Close();
                break;
    
            case 2:
                Console.WriteLine("I've had contact with programming since i was young but i always struggled and even though i have improved compared to those times, i still need to learn lots of concepts and much more its uses when solving real problems");
                Close();
                break;
        
            case 3:
                Console.WriteLine("I would say that almost everything like my clothing, my habits and more.");
                Close();
                break;
        
            case 4:
                Console.WriteLine("I would say Michael Jackson, Daft Punk, the ones behind Sonic The Hedgehog music and Britney Spears, after that the others doesn't suck. i'm simply not that engaged to their music");
                Close();
                break;
            case 5:
                Console.WriteLine("It is a hard pick, since i love almost the entire MJ discography, especially the one after Motown so i'll chose A Place with no Name and They don't care about us. Talking about daft punk the Discovery Album, Television Rules the Nation and the Random Access Memories album. About BS i would choose Kill the lights");
                Close();
                break;
            case 8:
                Console.WriteLine("Press any key to close");
                Close();
                break;
    
            default:
                Console.WriteLine("The option chosen is not valid.");
                Close();
                break;
        }
    }
    catch(Exception e)
    {
        Console.WriteLine("There's been an error");
    }
}


void Close()
{
    Console.ReadKey();
    Console.Clear();
}
