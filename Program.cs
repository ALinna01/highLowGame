using System;
using System.Runtime.InteropServices;

namespace highLowGame
{
    class Program
    {
        static void Main(string[] args) 
        {
            //while loop where program will run and restart. (so that the game / program doesn't fully shutdown each time game ends :D)
            bool isRunning = true;


            
                Console.WriteLine("Hello gambler!!! Welcome to the High-Low-Gambling-Game"); 
                Console.ReadLine();
                Console.WriteLine("I will generate a number (1-100), after this you the Gambler will guess whether the next number will be higher or lower...");
                Console.WriteLine("To guess higher or lower Press '1' for higher and '0' for lower, ok?");
                Console.ReadLine();
                Console.WriteLine("Press enter to continue.");
                Console.ReadLine();




            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("Round: 1");

                int score = 1;
                bool willContinue = true;
                while (willContinue)
                {

                 //generating a random number (two instances)
                Random randomGenerator = new Random();
                int secretNumber1 = randomGenerator.Next(1, 101);

                int secretNumber2 = randomGenerator.Next(1,101);
                
                Console.WriteLine($"{secretNumber1} higher or lower?");

                int userNum;
                while (int.TryParse(Console.ReadLine(), out userNum) == false || (userNum != 1 && userNum != 0))
                {
                    Console.WriteLine("Wrong input, try again...");
                }

                Console.WriteLine($"{secretNumber2}");
                
                if(userNum != 1 && userNum != 0)
                {
                    Console.WriteLine("wrong input! press 1 for higher and 0 for lower!!!");
                }

                if(secretNumber1 < secretNumber2 && userNum == 1)
                {
                willContinue = true;
                score++;
                Console.WriteLine($"Round: {score}");
                }
                else if(secretNumber1 > secretNumber2 && userNum == 1)
                    {
                        willContinue = false;
                        Console.WriteLine("WRONG!!! YOU LOSE");
                        Console.WriteLine($"your Score: {score}");
                    }
                  
                else if(secretNumber1 > secretNumber2 && userNum == 0)
                {
                willContinue = true;
                score++;
                Console.WriteLine($"Round: {score}");
                }
                else if(secretNumber1 < secretNumber2 && userNum == 0)
                    {
                        willContinue = false;
                        Console.WriteLine("WRONG!!! YOU LOSE");
                        Console.WriteLine($"your Score: {score}");
                    }
                else
                    {
                        willContinue = true;
                        Console.WriteLine("It's a tie, game will continue");
                        score++;
                        Console.WriteLine($"Round: {score}");


                    }

                
                }



                //Ending the isRunning loop & making sure the user inputs letter y or n.
                Console.WriteLine("");
                Console.WriteLine("Do you wish to try again? y/n");
                string yesNo = Console.ReadLine();
                
                while (yesNo != "y" && yesNo != "n")
                {
                    Console.WriteLine("invalid input!!! enter either 'y' or 'n!'");
                    yesNo = Console.ReadLine();
                }
                if(yesNo == "n")
                {
                    isRunning = false; //ends the program loop
                    Console.WriteLine("Thank you for playing!!!");
                }

            }
        }
    }
}