//Cesar Maldonado
//SpecialTopicsAssignment4

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// I use an enum so I can compare animal classifications by type instead of raw strings
enum AnimalClassification
{
    Mammal,
    Reptile,
    Extraterrestrial
}

// I use an interface to enforce that every animal must implement its own Feed() behavior
interface IFeedable
{
    void Feed(List<Animal> zoo);
}
abstract class Animal : IFeedable
{
    public string AnimalType { get; protected set; }
    public AnimalClassification Classification { get; protected set; }
    public string FavoriteFood { get; protected set; }
    public int Strength { get; protected set; }
    public int BirthDay { get; private set; }
    public int DeathDay { get; private set; }

    // I use a boolean to check if the animal is still alive
    public bool IsAlive
    {
        get { return DeathDay == 0; }
    }

    protected Animal(int birthDay)
    {
        BirthDay = birthDay;
        DeathDay = 0;
    }

    // I guard Die() so that a death day can never be overwritten once it has been set
    public void Die(int day)
    {
        if (IsAlive)
            DeathDay = day;
    }

    // I mark Feed() as virtual so Predator can override it with its own unique behavior
    public virtual void Feed(List<Animal> zoo)
    {
        if (!IsAlive) return;
        Console.WriteLine($"  {AnimalType} is eating {FavoriteFood}");
    }

    // I override ToString() so the Report event can print each animal's details in one call
    public override string ToString()
    {
        return $"  {AnimalType,-12} {Classification,-18} {FavoriteFood,-12} " +
               $"Strength:{Strength,-6} Born:{BirthDay}  Died:{DeathDay}";
    }
}


class Monkey : Animal //i use inheritance to avoid repeating the common properties and methods of all animals
{
    public Monkey(int birthDay) : base(birthDay)
    {
        AnimalType = "Monkey";
        Classification = AnimalClassification.Mammal;
        FavoriteFood = "Banana";
        Strength = 100;
    }
}

class Lion : Animal
{
    public Lion(int birthDay) : base(birthDay)
    {
        AnimalType = "Lion";
        Classification = AnimalClassification.Mammal;
        FavoriteFood = "Deer";
        Strength = 200;
    }
}

class Alligator : Animal
{
    public Alligator(int birthDay) : base(birthDay)
    {
        AnimalType = "Alligator";
        Classification = AnimalClassification.Reptile;
        FavoriteFood = "Snakes";
        Strength = 250;
    }
}

class Predator : Animal
{
    private List<Animal> _pendingKills = new List<Animal>();

    public Predator(int birthDay) : base(birthDay)
    {
        AnimalType = "Predator";
        Classification = AnimalClassification.Extraterrestrial;
        FavoriteFood = "Everything";
        Strength = 10000;
    }

    // I override Feed() so the Predator eats every other live animal instead of
    // just its favorite food (polymorphism)
    public override void Feed(List<Animal> zoo)
    {
        if (!IsAlive) return;

        Console.WriteLine($"  Predator is eating Everything");

        foreach (Animal a in zoo)
        {
            if (a == this || !a.IsAlive) continue;
            Console.WriteLine($"  Predator eats {a.AnimalType}");
            _pendingKills.Add(a);
        }
    }

    // I apply kills after the loop finishes to avoid mutating the list mid-iteration
    public void ApplyKills(int day)
    {
        foreach (Animal a in _pendingKills)
            a.Die(day);
        _pendingKills.Clear();
    }
}

class ZooKeeper
{
    static List<Animal> zoo = new List<Animal>();
    static int currentDay = 1;

    static void Main(string[] args)
    {
        List<string> commandQueue = new List<string>();

        // I wrap the file reading in try/catch so the program never crashes on a bad path
        try
        {
            FileStream stream = new FileStream(@"C:\temp\AS4 input2.txt", FileMode.Open);
            StreamReader reader = new StreamReader(stream);

            string inputString;
            while ((inputString = reader.ReadLine()) != null)
            {
                string trimmed = inputString.Trim();
                if (trimmed != "")
                    commandQueue.Add(trimmed);
            }
            reader.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading input file: {ex.Message}");
            Console.ReadLine();
            return;
        }

        // I read all commands first and then process them as required by the assignment
        foreach (string command in commandQueue)
        {
            ProcessCommand(command);
        }

        Console.ReadLine();
    }

    static void ProcessCommand(string line)
    {
        string[] tokens = line.Split(new char[] { ' ' },
                                     StringSplitOptions.RemoveEmptyEntries);
        string cmd = tokens[0];

        switch (cmd)
        {
            case "Birth": HandleBirth(tokens[1]); break;
            case "Death": HandleDeath(tokens[1]); break;
            case "Fight": HandleFight(tokens[1], tokens[2]); break;
            case "Feeding": HandleFeeding(); break;
            case "Plague": HandlePlague(tokens[1]); break;
            case "Sunrise": HandleSunrise(); break;
            case "Report": HandleReport(); break;
        }
    }

    //this instantiates the correct animal subclass and adds it to the zoo
    static void HandleBirth(string animalType)
    {
        Animal newAnimal = null;

        switch (animalType)
        {
            case "Monkey": newAnimal = new Monkey(currentDay); break;
            case "Lion": newAnimal = new Lion(currentDay); break;
            case "Alligator": newAnimal = new Alligator(currentDay); break;
            case "Predator": newAnimal = new Predator(currentDay); break;
        }

        if (newAnimal != null)
        {
            zoo.Add(newAnimal);

            // I check the first letter so I print "An" before vowels like "An Alligator"
            
            string article = "AEIOUaeiou".Contains(animalType[0]) ? "An" : "A";
            Console.WriteLine($"{article} {animalType} has been born on day {currentDay}.");
        }
    }

    //this kills the first live animal of the given type
    static void HandleDeath(string animalType)
    {
        Animal target = FindFirstLive(animalType);
        if (target != null)
        {
            target.Die(currentDay);
            Console.WriteLine($"  {animalType} has died from natural causes on day {currentDay}.");
        }
    }

    //comparing the strengths to decide the loser animal, which then the weaker animal dies 
    static void HandleFight(string type1, string type2)
    {
        Animal a1 = FindFirstLive(type1);
        Animal a2 = FindFirstLive(type2);

        if (a1 == null || a2 == null) return;

        Animal loser = (a1.Strength >= a2.Strength) ? a2 : a1;
        loser.Die(currentDay);
        Console.WriteLine($"  {a1.AnimalType} fought {a2.AnimalType}. " +
                          $"{loser.AnimalType} was killed.");
    }

    static void HandleFeeding()
    {
        Console.WriteLine(); 
        Console.WriteLine("Feeding time!");
        foreach (Animal a in zoo)
        {
            if (!a.IsAlive) continue;

            a.Feed(zoo);

            // I use "is" pattern matching to safely cast and call ApplyKills
           
            if (a is Predator pred)
                pred.ApplyKills(currentDay);
        }
    }

    //i used Enum.Parse in a try/catch so an unknown classification string
    //    never causes an unhandled exception
    static void HandlePlague(string classificationStr)
    {
        AnimalClassification target;
        try
        {
            target = (AnimalClassification)Enum.Parse(
                         typeof(AnimalClassification), classificationStr);
        }
        catch (ArgumentException)
        {
            return;
        }

        Console.WriteLine(); 
        Console.WriteLine($"Plague broke out among {classificationStr}s!");
        foreach (Animal a in zoo)
        {
            if (a.IsAlive && a.Classification == target)
            {
                Console.WriteLine($"  {a.AnimalType} has been killed by the plague.");
                a.Die(currentDay);
            }
        }
    }

    static void HandleSunrise()
    {
        Console.WriteLine(); 
        currentDay++;
        Console.WriteLine($"Sunrise! It is now day {currentDay}.");
    }

    //prints every animal ever tracked with a blank line before the report
    
    static void HandleReport()
    {
        Console.WriteLine(); // intentional blank line — separates report from prior events
        Console.WriteLine("=== Zoo Report ===");
        foreach (Animal a in zoo)
            Console.WriteLine(a.ToString());
        Console.WriteLine("==================");
    }

    //this returns the first live animal of a given type, or null if none exist
    static Animal FindFirstLive(string animalType)
    {
        foreach (Animal a in zoo)
        {
            if (a.AnimalType == animalType && a.IsAlive)
                return a;
        }
        return null;
    }
}