using System; 

class Program
{
    static void Main(string[] args)
    {
        
        Random random = new Random ();  // Initialization of random number generator
        bool playAgain = true;          // Values to be used inside program
        int min = 1;                        
        int max = 100;
        int guess; 
        int number;
        int guesses;
        string response;

        while (playAgain == true)      // Block of code within WHILE will be executed repeatedly if true
        {
            guess = 0;
            guesses = 0;
            response = "";
            number = random.Next(min, max + 1);

            while (guess != number)
            {
                Console.WriteLine("Guess a number between " + min + " - " + max + " : "); // Variables that represent the minimum and maximum for the guess. Operators are added in between to string the variables to the static text
                guess = Convert.ToInt32(Console.ReadLine()); // Transforms text to an int 
                Console.WriteLine("Guess: " + guess);

                if (guess > number)
                {
                    Console.WriteLine(guess + " is too high!"); // If and else if is the decision making portion. In this case, it determines whether a guess is too high or too low
                }
                else if (guess < number)
                {
                    Console.WriteLine(guess + " is too low!");
                    
                }
                guesses++;                      // The unary increment adds 1 to its value
            }
            Console.WriteLine("YOU WIN!");
            Console.WriteLine("Number: " + number);
            Console.WriteLine("Guesses: " + guesses);   

            Console.WriteLine("Would you like to play again? (Y/N): ");
            response = Console.ReadLine();     // Requests user input (usually enter) but in this case, y or n 
            response = response.ToUpper();     // Allows user to use capital or lowercase (y/n or Y/N)

            if (response == "Y")
            {
                playAgain = true;
            }
            else 
            {
                playAgain = false;
            }
       }
        Console.WriteLine("Thanks for playing!");
       
        Console.ReadKey();      // User presses a key to exit
       
       
       
       
       
       
       
       
       
       
        
    }
}
