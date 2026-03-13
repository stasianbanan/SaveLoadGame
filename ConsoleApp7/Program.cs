Random rnd = new Random();

string[,] pole =
{
    {"[_]","[_]","[_]"},
    {"[_]","[_]","[_]"},
    {"[_]","[_]","[_]"},
};

int countUser = 0;

while (true)
{
    ShowPole();

    string winner = CheckWinner();
    if (winner != null)
    {
        Console.WriteLine(winner + " WIN!");
        break;
    }

    UserMove();

    if (countUser == 5)
    {
        Console.WriteLine("DRAW!");
        break;
    }

    BotMove();
}


void ShowPole()
{
    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < 3; j++)
        {
            Console.Write(pole[i,j] + " ");
        }
        Console.WriteLine();
    }
}

string CheckWinner()
{
    string[] players = { "[X]", "[0]" };

    foreach (var player in players)
    {
       
        for (int i = 0; i < 3; i++)
        {
            if (pole[i,0] == player && pole[i,1] == player && pole[i,2] == player)
                return player;
        }
       
        for (int j = 0; j < 3; j++)
        {
            if (pole[0,j] == player && pole[1,j] == player && pole[2,j] == player)
                return player;
        }
        
        if (pole[0,0] == player && pole[1,1] == player && pole[2,2] == player)
            return player;
        if (pole[0,2] == player && pole[1,1] == player && pole[2,0] == player)
            return player;
    }
    return null;
}

void UserMove()
{
    while (true)
    {
        Console.WriteLine("Your move! Enter row (0-2): ");
        int.TryParse(Console.ReadLine(), out int userY);
        Console.WriteLine("Enter column (0-2): ");
        int.TryParse(Console.ReadLine(), out int userX);

        if (pole[userY,userX] == "[_]")
        {
            pole[userY,userX] = "[X]";
            countUser++;
            break;
        }
        else
        {
            Console.WriteLine("Cell occupied, try again.");
        }
    }
}

void BotMove()
{
    while (true)
    {
        int botY = rnd.Next(0,3);
        int botX = rnd.Next(0,3);

        if (pole[botY,botX] == "[_]")
        {
            pole[botY,botX] = "[0]";
            break;
        }
    }
}
string path = "task.File";

using (StreamWriter sw = new StreamWriter(path))
{
    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < 3; j++)
        {
            sw.Write(pole[i,j]);
        }
        sw.WriteLine();
    }
    sw.Close();
}

string[] lines = File.ReadAllLines(path);
{
    for (int i = 0; i < 3; i++)
    {
        string line = lines[i];
        for (int j = 0; j < 3; j++)
        {
            pole[i, j] = line[3];
        }
    }
  
    foreach (var line in lines)
    {
        Console.WriteLine(line);
    }
}