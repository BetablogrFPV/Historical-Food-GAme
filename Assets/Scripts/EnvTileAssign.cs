using UnityEngine;
/*
public class EnvAnimScript() : MonoBehaviour
{   
    public int[][] map = new int[3][3];
    public string[][] tiles = new string[5][5];
    

    void Awake()
    {
        //add tile images to tiles array 
        int m = 0;
        for(int i=0;i<5; i++)
        {
            for(int n=0;n<5; n++)
            {
                m += 1;
                tiles[i][n] = "EnvTile_"+m;
            }        
        }
    }

     // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //if(getNorth() == 1)
        //Continue if Statements for each combination


    }


    //get if neighbouring tiles
    public int GetNorth()
    {
        TileBase current = tilemap.GetTile(cell);
        TileBase north = tilemap.GetTile(cell + Vector2Int.up);

        return current != null && north == current ? 1 : 0;
    }
    public int GetEast()
    {
        TileBase current = tilemap.GetTile(cell);
        TileBase East = tilemap.GetTile(cell + Vector2Int.right);

        return current != null && East == current ? 1 : 0;
    }
    public int GetSouth()
    {
        TileBase current = tilemap.GetTile(cell);
        TileBase South = tilemap.GetTile(cell + Vector2Int.down);

        return current != null && South == current ? 1 : 0;
    }
    public int GetWest()
    {
        TileBase current = tilemap.GetTile(cell);
        TileBase West = tilemap.GetTile(cell + Vector2Int.left);

        return current != null && West == current ? 1 : 0;
    }
}

*/