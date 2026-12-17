
# Procedural Dungeon Generator - Raylib CS

A procedural dungeon generator made with Raylib cs. First, it splits your screen into tiles, and then generates random rooms and connects them with a "drunkard's walk"
which takes a step in any direction but is slightly biased (60%) to move towards the center of the next room. This bias makes the paths between the rooms seem natural, 
and you can tweak it to add or decrease the randomness. Each filled tile is assigned a value of 1, and each empty tile is 0.
It then changes the values of the tiles by checking its neighbouring ones based on how many are filled. Here's the key:

## Basics

0 - Empty Tile

1 - Filled Tile

## Advanced

2 - Completely surrounded by floors

3 - Floor below us (Above wall)

4 - Floor above us (Below wall)

5 - Floor to our left (Right wall)

6 - Floor to our right (Left wall)
_Corners_
7 - Bottom-left outer corner (floor at top-right)

8 - Bottom-right outer corner (floor at top-left)

9 - Top-left outer corner (floor at bottom-right)

10 - Top-right outer corner (floor at bottom-left)

11 - Top-left inner corner (floor below and right)

12 - Top-right inner corner (floor below and left)

13 - Bottom-left inner corner (floor above and right)

14 - Bottom-right inner corner (floor above and left)

Hitting the space bar regenerates everything on the screen.
You can further assign textures to the tiles based on its value.

This is my second ever coding project and I rather enjoyed it. C# was nice to work with and very structured, so it's easy to manage.




https://github.com/user-attachments/assets/cb4eaebc-f8ef-410a-9301-ef802e64286f


