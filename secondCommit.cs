using System.Reflection.Metadata;
using Raylib_cs;



//window
int windowWidth = 1280;
int windowLength = 720;

int tileWidth = 16;

//safety so that the tils scale properly. 
//if you dont want this. delete or comment out the following if statement 
if (windowWidth % tileWidth != 0 || windowLength % tileWidth != 0)
{
    Console.WriteLine("Error: Window size must divide evenly by tileWidth!");
    return; // Safely stops the program before opening a broken window
}

//grid amount
int gridWidth = windowWidth / tileWidth;
int gridHeight = windowLength / tileWidth;



Raylib.InitWindow(windowWidth, windowLength, "Procedural Dungeon Generator");
Raylib.SetTargetFPS(30);

//main floor(base)
DungeonGrid floor = new DungeonGrid(gridWidth, gridHeight, tileWidth);

//INSPECT CODE

int minRoomWidth = 10;
int maxRoomWidth = 30;

int minRoomHeight = 10;
int maxRoomHeight= 20;

int minPaddingX = 10;
int minPaddingY = 10; //minimum space between rooms

DungeonGenerator generator = new DungeonGenerator(minRoomWidth, maxRoomWidth, minRoomHeight, maxRoomHeight, minPaddingX, minPaddingY);


Random randomRooms = new Random();

int minRooms = 3;
int maxRooms = 7;

int chosenRandomRooms = randomRooms.Next(minRooms, maxRooms);


int roomsCreated = 0;
int attempts = 0;
int maxAttempts = 100; //cap this at whatever value you want. Try keeping it low for optimization 

while (roomsCreated < chosenRandomRooms && attempts < maxAttempts)
{
    for (int i = 0; i < chosenRandomRooms; i++)
    {

        attempts++;
        if (generator.CarveRoom(floor))
        {
            roomsCreated++;
        }
        
    
    }

}
generator.drunkardsWalk(floor);




while (!Raylib.WindowShouldClose())
{
    //begin drawings
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);

    
    //calls the draw function for the obect we created
    floor.Draw();
    


    Raylib.EndDrawing();
}

Raylib.CloseWindow();



//generates grid
public class DungeonGrid
{
    //array of tiles
    private int[,] tiles;
    private int width;
    private int height;
    private int tileSize;

    public DungeonGrid(int width, int height, int tileSize)
    {
        this.width = width;
        this.height = height;
        this.tileSize = tileSize;
        tiles = new int[height, width];
    }

    public void Draw()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                int posX = i * tileSize;
                int posY = j * tileSize;

                Color tileColor = (tiles[j, i] == 0) ? Color.DarkGray : Color.LightGray;
                

                //tileSize - 1 is so that you can see the edge borders. Purely visual. Remove it for actual games
                Raylib.DrawRectangle(posX, posY, tileSize - 1, tileSize - 1, tileColor);

            }
        }
    }

    public int Width => width;
    public int Height => height;
    public void SetRectangle(int x, int y, int value) //the naming might be a bit confusing but this just assigns the value of the tile position you gave the function to the value you gave
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            tiles[y, x] = value;
        }
    }


    public int GetTile(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return tiles[y, x];
        }
        return 0; 
    }


}


public class DungeonGenerator
{
    private int minRoomWidth;
    private int maxRoomWidth;
    private int minRoomHeight;
    private int maxRoomHeight;
    private int minPaddingX;
    private int minPaddingY;
    public List<(int x, int y)> roomCenters= new List<(int x, int y)>();
    public List<(int x, int y)> RoomCenters => roomCenters;

    public int currentX;
    public int currentY;
    private Random rng = new Random();


    public DungeonGenerator(int minRoomWidth, int maxRoomWidth, int minRoomHeight, int maxRoomHeight, int minPaddingX, int minPaddingY)
    {
        this.minRoomWidth = minRoomWidth;
        this.maxRoomWidth = maxRoomWidth;

        this.minRoomHeight = minRoomHeight;
        this.maxRoomHeight = maxRoomHeight;

        this.minPaddingX = minPaddingX;
        this.minPaddingY = minPaddingY;

    }

    public bool CarveRoom(DungeonGrid grid)
    {
        int chosenWidth = rng.Next(minRoomWidth, maxRoomWidth + 1);
        int chosenLength = rng.Next(minRoomHeight, maxRoomHeight + 1);

        int startX = rng.Next(1, grid.Width - chosenWidth); 
        int startY = rng.Next(1, grid.Height - chosenLength);




        

        for (int i = startX - minPaddingX ; i <= startX + chosenWidth + minPaddingX; i++)   
        {
            for (int j = startY - minPaddingY; j <= startY + chosenLength + minPaddingY; j++)
            {
                if (grid.GetTile(i, j) == 1)
                {
                    
                    return false; 
                    
                }
            }
        }

        for (int i = startX; i < startX + chosenWidth; i++)
        {
            for (int j = startY; j < startY + chosenLength; j++)
            {
                grid.SetRectangle(i, j, 1);
                
            }
        }
        int centerX = startX + (chosenWidth / 2);
        int centerY = startY + (chosenLength / 2);

        void carveProtrusions()
        {
            int minProtrusions = 0;
            int maxProtrusions = 3;

            int minProtrusionWidth = 3;
            int maxProtrusionWidth = 5;

            int minProtrusionLength = 5;
            int maxProtrusionLength = 7;

            


            int randomProtrusions = rng.Next(minProtrusions, maxProtrusions + 1);
            Console.WriteLine(randomProtrusions);
            for (int i = 0; i <= randomProtrusions; i++)
            {
                
                int chosenProtrusionWidth = rng.Next(minProtrusionWidth, maxProtrusionWidth + 1);
                int chosenProtrusionLength = rng.Next(minProtrusionLength, maxProtrusionLength + 1);
                

                // !Important! 1 - UP
                //             2 - RIGHT
                //             3 - DOWN
                //             4 - LEFT
                int randomSide = rng.Next(1, 5);    
                
                int protX = 0;
                int protY = 0;

                switch (randomSide)
                {
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }

                
                for (int j = startX; j < startX + chosenWidth; j++)
                {
                    for (int k = startY; k < startY + chosenLength; k++)
                    {
                
                        grid.SetRectangle(j, k, 1);
                
                    }
                }
                
            }
        }
        
        carveProtrusions();

        roomCenters.Add((centerX, centerY));
        return true;

        
    }

    public void drunkardsWalk(DungeonGrid grid)
    {
        /*foreach (List<(int x, int y)> center in RoomCenters)
        {
            currentX = center;
        }
        */

        for (int center = 0; center < roomCenters.Count - 1; center++)
        {
            currentX = roomCenters[center].x;
            currentY = roomCenters[center].y;

            int nextCenterX = roomCenters[center + 1].x;
            int nextCenterY = roomCenters[center + 1].y;

            while (currentX != nextCenterX || currentY != nextCenterY)
            {
                int randomDirection = rng.Next(0, 100);

            // !Important! 1 - UP
            //             2 - RIGHT
            //             3 - DOWN
            //             4 - LEFT

            

            
            switch (randomDirection)
            {
                case <= 60: //change this value to decrease and increase the bias towards the next center
                    if (currentY != nextCenterY || currentX != nextCenterX)
                    {
                        int switchRandomXY = rng.Next(0, 2);
                        if (switchRandomXY == 1 && currentX != nextCenterX )
                            {
                                if (currentX < nextCenterX)
                                {
                                    currentX++;
                                }
                                else
                                {
                                    currentX--;
                                }
                            }
                        else if (switchRandomXY == 0 && currentY != nextCenterY)
                            {
                                if (currentY < nextCenterY)
                                {
                                    currentY++;
                                }
                                else
                                {
                                    currentY--;
                                }
                            }

                    }
                    
                    break;
                case > 60:

                    int switchRandomDirection = rng.Next(1, 5);
                    switch (switchRandomDirection)
                        {
                            case 1:
                                currentY++;
                                break;
                            case 2:
                                currentX++;
                                break;
                            case 3:
                                currentY--;
                                break;
                            case 4:
                                currentX--;
                                break;
                    
                        }
                    break;
                
                
            }
            currentX = Math.Clamp(currentX, 1, grid.Width - 2);
            currentY = Math.Clamp(currentY, 1, grid.Height - 2);

            grid.SetRectangle(currentX, currentY, 1);

            }
            
            
            

        }
    }
}
