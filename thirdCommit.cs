using System.Collections;
using System.Reflection.Metadata;
using Raylib_cs;



window
int windowWidth = 1280;
int windowLength = 720;

int tileWidth = 16;

safety so that the tils scale properly. 
if you dont want this. delete or comment out the following if statement 
if (windowWidth % tileWidth != 0 || windowLength % tileWidth != 0)
{
    Console.WriteLine("Error: Window size must divide evenly by tileWidth!");
    return; 
}

grid amount
int gridWidth = windowWidth / tileWidth;
int gridHeight = windowLength / tileWidth;






Raylib.InitWindow(windowWidth, windowLength, "Procedural Dungeon Generator");
Raylib.SetTargetFPS(30);

main floor(base)
DungeonGrid floor = new DungeonGrid(gridWidth, gridHeight, tileWidth);



int minRoomWidth = 10;
int maxRoomWidth = 30;

int minRoomHeight = 10;
int maxRoomHeight= 20;

int minPaddingX = 10;
int minPaddingY = 10; minimum space between rooms

DungeonGenerator generator = new DungeonGenerator(minRoomWidth, maxRoomWidth, minRoomHeight, maxRoomHeight, minPaddingX, minPaddingY);




Random randomRooms = new Random();

int minRooms = 3;
int maxRooms = 7;

int chosenRandomRooms = randomRooms.Next(minRooms, maxRooms);


int roomsCreated = 0;
int attempts = 0;
int maxAttempts = 100; cap this at whatever value you want. Try keeping it low for optimization 


void GenerateNewDungeon()
{
    floor.Clear();
    generator.roomCenters.Clear();

    int chosenRandomRooms = randomRooms.Next(minRooms, maxRooms);
    int roomsCreated = 0;
    int attempts = 0;

    while (roomsCreated < chosenRandomRooms && attempts < maxAttempts)
    {
        attempts++;
        if (generator.CarveRoom(floor))
        {
            roomsCreated++;
        }
    }

    generator.drunkardsWalk(floor);
    generator.TileChecker(floor);
    generator.TileCleaner(floor);



}


GenerateNewDungeon();


while (!Raylib.WindowShouldClose())
{
    begin drawings
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);

    
    calls the draw function for the obect we created
    floor.Draw();
    
    if (Raylib.IsKeyPressed(KeyboardKey.Space))
    {
        GenerateNewDungeon();
    }



    Raylib.EndDrawing();
}

Raylib.CloseWindow();



generates grid
public class DungeonGrid
{
    array of tiles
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


    public void Clear()
    {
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

                Color tileColor = Color.DarkGray;

            
            switch (tiles[j, i])
            {
                case 0: 
                    tileColor = Raylib.GetColor(0x03045EFF); 
                    break;
                case 1: 
                    tileColor = Raylib.GetColor(0x023E8AFF);
                    break;
                case 2: 
                    tileColor = Color.Gold;
                    break;
                case 3:
                    tileColor = Raylib.GetColor(0x0096C7FF);
                    break;
                case 4: 
                    tileColor = Raylib.GetColor(0x48CAE4FF);
                    break;
                case 5: 
                    tileColor = Raylib.GetColor(0xA8DADCFF);
                    break;
                case 6: 
                    tileColor = Raylib.GetColor(0xEAE2B7FF);
                    break;
                case 7: 
                    tileColor = Raylib.GetColor(0xFCBF49FF);
                    break;
                case 8: 
                    tileColor = Raylib.GetColor(0xF77F00FF);
                    break;
                case 9: 
                    tileColor = Raylib.GetColor(0xEF476FFF);
                    break;
                case 10: 
                    tileColor = Raylib.GetColor(0xD90429FF); 
                    break;
                
            }

                tileSize - 1 is so that you can see the edge borders. Purely visual. Remove it for actual games
                Raylib.DrawRectangle(posX, posY, tileSize - 1, tileSize - 1, tileColor);

            }
        }
    }

    public int Width => width;
    public int Height => height;
    public void SetRectangle(int x, int y, int value) the naming might be a bit confusing but this just assigns the value of the tile position you gave the function to the value you gave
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

    public void TileChecker(DungeonGrid grid)
    {
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                int currentTile = grid.GetTile(x, y);
                if (currentTile != 0)
                {
                    continue;
                }
                int tileAbove = grid.GetTile(x, y - 1);
                int tileDown = grid.GetTile(x, y + 1);
                int tileRight = grid.GetTile(x + 1, y);
                int tileLeft = grid.GetTile(x - 1, y);

                 !Important! 2 - Normal Empty Floor
                             3 - Floor below us(Above wall)
                             4 - Floor above us(Below wall)
                             5 - Floor to our left(Right wall)
                             6 - Floor to our right(Left wall)
                             7 - Corner pointing right UP(Left corner)
                             8 - Corner pointing left UP(Right corner)
                             9 - Corner pointing right DOWN(Left corner)
                             10 - Corner pointing left DOWN(Right corner)
                


                if (tileAbove == 1 && tileDown == 1 && tileLeft == 1 && tileRight == 1)
                {
                    grid.SetRectangle(x, y, 2);
                }

                above wall
                else if (tileDown == 1 && tileAbove != 1)
                {
                    grid.SetRectangle(x, y, 3);
                }
                
                below wall
                else if (tileDown != 1 && tileAbove == 1)
                {
                    grid.SetRectangle(x, y, 4);
                }
                
                right wall
                else if (tileLeft == 1 && tileRight != 1)
                {
                    grid.SetRectangle(x, y, 5);
                }

                left wall
                else if (tileLeft != 1 && tileRight == 1)
                {
                    grid.SetRectangle(x, y, 6);
                }

            
            }
        }


        
    }

    public void TileCleaner(DungeonGrid grid)
    {
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                int currentTile = grid.GetTile(x, y);
                if (currentTile != 0)
                {
                    continue;
                }
                int tileAbove = grid.GetTile(x, y - 1);
                int tileDown = grid.GetTile(x, y + 1);
                
                int tileAboveRight = grid.GetTile(x + 1, y - 1);
                int tileAboveLeft = grid.GetTile(x - 1, y - 1);
                
                int tileDownRight = grid.GetTile(x + 1, y + 1);
                int tileDownLeft = grid.GetTile(x - 1, y + 1);
                
                int tileRight = grid.GetTile(x + 1, y);
                int tileLeft = grid.GetTile(x - 1, y);

                 !Important! 2 - Normal Empty Floor
                             3 - Floor below us(Above wall)
                             4 - Floor above us(Below wall)
                             5 - Floor to our left(Right wall)
                             6 - Floor to our right(Left wall)
                 Corners
                             7 - Corner pointing left UP UP(Right corner)
                             8 - Corner pointing left UP DOWN(Right corner)

                             9 - Corner pointing right UP UP(Left corner)
                             10 - Corner pointing right UP DOWN(Left corner)
                
                             11 - Corner pointing left DOWN UP(Right corner)
                             12 - Corner pointing left DOWN DOWN(Right corner)
                
                             13 - Corner pointing right DOWN UP(Left corner)
                             14 - Corner pointing right DOWN DOWN(Left corner)
                

                if (tileAboveRight == 1 && tileAbove != 0 && tileRight != 0)
                {
                    grid.SetRectangle(x, y, 7);
                }
                else if (tileAboveRight == 1 && tileAbove != 0 && tileRight != 0)
                {
                    grid.SetRectangle(x, y, 7);
                }
                
                else if (tileAboveLeft == 1 && tileAbove != 0 && tileLeft != 0)
                {
                    grid.SetRectangle(x, y, 8);
                }
                else if (tileDownRight == 1 && tileDown != 0 && tileRight != 0)
                {
                    grid.SetRectangle(x, y, 9);
                }
                else if (tileDownLeft == 1 && tileDown != 0 && tileLeft != 0)
                {
                    grid.SetRectangle(x, y, 10);
                }
            
            }
        }
    }
     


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
                int minProtrusions = 2;
                int maxProtrusions = 7;

                int minProtrusionWidth = 3;
                int maxProtrusionWidth = 5;

                int minProtrusionLength = 2;
                int maxProtrusionLength = 3;

                int randomProtrusions = rng.Next(minProtrusions, maxProtrusions + 1);
              
                for (int i = 0; i < randomProtrusions; i++)
                {
                    int chosenProtrusionWidth = rng.Next(minProtrusionWidth, maxProtrusionWidth + 1);
                    int chosenProtrusionLength = rng.Next(minProtrusionLength, maxProtrusionLength + 1);

                     !Important! 1 - UP
                                 2 - RIGHT
                                 3 - DOWN
                                 4 - LEFT
                    int randomSide = rng.Next(1, 5);    
                    
                    int anchorX = 0;
                    int anchorY = 0;

                    
                    int incrementX = 1;
                    int incrementY = 1;

                    switch (randomSide)
                    {
                        case 1:  
                            anchorY = startY - 1;
                            anchorX = rng.Next(startX, startX + chosenWidth);
                            incrementX = (rng.Next(0, 2) == 0) ? -1 : 1;
                            incrementY = -1;  
                            break;

                        case 2: 
                            anchorY = rng.Next(startY, startY + chosenLength);
                            anchorX = startX + chosenWidth;
                            incrementX = 1;
                            incrementY = (rng.Next(0, 2) == 0) ? -1 : 1;
                            break;

                        case 3: 
                            anchorY = startY + chosenLength;
                            anchorX = rng.Next(startX, startX + chosenWidth);
                            incrementX = (rng.Next(0, 2) == 0) ? -1 : 1;
                            incrementY = 1; 
                            break;

                        case 4: 
                            anchorY = rng.Next(startY, startY + chosenLength);
                            anchorX = startX - 1;
                            incrementX = -1;
                            incrementY = (rng.Next(0, 2) == 0) ? -1 : 1;
                            break;
                    }

                    
                    for (int h = 0; h < chosenProtrusionWidth; h++) 
                    {  
                        for (int l = 0; l < chosenProtrusionLength; l++)
                        {
                             Multiply the step count by incrementX/incrementY to step safely in any direction
                            grid.SetRectangle(anchorX + (h * incrementX), anchorY + (l * incrementY), 1);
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

             !Important! 1 - UP
                         2 - RIGHT
                         3 - DOWN
                         4 - LEFT

            

            
            switch (randomDirection)
            {
                case <= 60: change this value to decrease and increase the bias towards the next center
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
