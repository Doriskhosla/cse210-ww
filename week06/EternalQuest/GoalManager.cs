using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GoalManager
{

    private List<Goal> _goals;
    private int _score;


    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            DisplayPlayerInfo();

            // menu


            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            Console.Write("Select a choice: ");

            choice = Console.ReadLine() ?? "";


            if (choice == "1")
            {

                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalNames();
            }

            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
        }
    }


    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

    }

    public void ListGoalDetails()
    {

        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }


    }



    public void CreateGoal()
    {

        Console.WriteLine("The types of Goals are:");

        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Which type of goal would you like to create? ");

        string choice = Console.ReadLine() ?? "";


        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());


        if (choice == "1")
        {
            SimpleGoal goal = new SimpleGoal(name, description, points);
            _goals.Add(goal);
        }


        else if (choice == "2")
        {
            EternalGoal goal = new EternalGoal(name, description, points);
            _goals.Add(goal);


        }

        else if (choice == "3")
        {
            Console.Write("How many times does this goal need to be accomplished? ");
            int target = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine() ?? "0");

            ChecklistGoal goal = new ChecklistGoal(
                name,
                description,
                points,
                target,
                bonus);

            _goals.Add(goal);
        }




    }


    public void RecordEvent()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        Console.Write("Which goal did you accomplish? ");
        int choice = int.Parse(Console.ReadLine() ?? "0");

        int pointsEarned = _goals[choice - 1].RecordEvent();

        _score += pointsEarned;

        Console.WriteLine($"Congratulations! You earned {pointsEarned} points. ");
        Console.WriteLine($"You now have {_score} points.");
    }



    public void SaveGoals()
    {
        Console.Write("What is the filename? ");
        string fileName = Console.ReadLine() ?? "";

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }


    public void LoadGoals()
    {
        Console.Write("What is the filename? ");
        string fileName = Console.ReadLine() ?? "";

        string[] lines = File.ReadAllLines(fileName);

        _score = int.Parse(lines[0]);

        _goals.Clear();


        foreach (string line in lines.Skip(1))
        {
            Console.WriteLine(line);

            if (line.StartsWith("SimpleGoal:"))
            {
                // create SimpleGoal

                string data = line.Replace("SimpleGoal:", "");
                string[] parts = data.Split(',');

                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);

                SimpleGoal goal = new SimpleGoal(
                    name,
                    description,
                    points);

                _goals.Add(goal);
            }
            else if (line.StartsWith("EternalGoal:"))
            {
                // create EternalGoal

                string data = line.Replace("EternalGoal:", "");
                string[] parts = data.Split(',');

                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);

                EternalGoal goal = new EternalGoal(
                    name,
                    description,
                    points);

                _goals.Add(goal);



            }
            else if (line.StartsWith("ChecklistGoal:"))
            {

                // create ChecklistGoal
                string data = line.Replace("ChecklistGoal:", "");
                string[] parts = data.Split(',');

                string name = parts[0];
                string description = parts[1];
                int points = int.Parse(parts[2]);
                int target = int.Parse(parts[3]);
                int bonus = int.Parse(parts[4]);

                ChecklistGoal goal = new ChecklistGoal(
                    name,
                    description,
                    points,
                    target,
                    bonus);

                _goals.Add(goal);


            }
        }
    }



}