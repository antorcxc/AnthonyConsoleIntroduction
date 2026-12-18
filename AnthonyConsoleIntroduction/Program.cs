//using System;

try
{
    Console.WriteLine("Hey everyone, I'm Anthony");

    Console.WriteLine("1- Who exactly are you?," +
                      " 2- What is your relation with programming?," +
                      " 3- Is there anything you would like to change?");

    var option = Convert.ToInt32(Console.ReadLine());

    switch (option)
    {
        case 1:
            Console.WriteLine("Well I'm a young boy that loves videogames, music, videogames, tech and other topics. I am introvert, so i don't socialize very often");
            break;
    
        case 2:
            Console.WriteLine("I've had contact with programming since i was young but i always struggled and even though i have improved compared to those times, i still need to learn lots of concepts and much more its uses when solving real problems");
            break;
        
        case 3:
            Console.WriteLine("I would say that almost everything like my clothing, my habits and more.");
            break;
    
        default:
            Console.WriteLine("The option chosen is not valid.");
            break;
    }
}
catch(Exception e)
{
    Console.WriteLine("There's been an error");
}


