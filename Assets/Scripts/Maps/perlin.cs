using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using System;
public class perlin : MonoBehaviour{
    List<TileBase> tileList;
    List<TileBase> obstacleList;
    public List<TileBase> waterBiomeList;
    public List<TileBase> grassBiomeList ;
    public List<TileBase> obstacle1BiomeList;
    public List<TileBase> obstacle2BiomeList;
    public List<TileBase> obstacle3BiomeList;
    public TileBase water;
    public TileBase grass;
    public TileBase obstacle1;
    public TileBase obstacle2;
    public TileBase obstacle3;

    public Tilemap tileMapGround;
    public Tilemap tileMapObstacles;
    public Tilemap tileMapWater;
    public Tilemap tileMapDecorativeWater;
    public Tilemap tileMapInvisibleWalls;

    public int mapWidth =100;
    public int mapHeight = 100;
    public int radiusOstacleFreeZone = 5; //rayon de la zone au centre de la map qui ne contiendra pas d'obstacle
    int mapCenterWidth;
    int mapCenterHeight;

    int seedMap;
    int seedObstacle;
    float magnification;

    public int biomeID;
    public static List<string> Biomes = new List<string>{"Summer", "Spring", "Fall", "Winter"};

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChooseBiome();
        CreateTileset();
        CreateObstacleList();
        GenerateMap();
        GenerateWallsandDecorativeWater();

        tileMapObstacles.GetComponent<TilemapCollider2D>().enabled = false;
        tileMapWater.GetComponent<TilemapCollider2D>().enabled = false;
        tileMapObstacles.GetComponent<TilemapCollider2D>().enabled = true;
        tileMapWater.GetComponent<TilemapCollider2D>().enabled = true;

        AstarPath.active.Scan();
    }

    void ChooseBiome(){
        biomeID = UnityEngine.Random.Range(0,4);
        water = waterBiomeList[biomeID];
        grass = grassBiomeList[biomeID];
        obstacle1 = obstacle1BiomeList[biomeID];
        obstacle2 = obstacle2BiomeList[biomeID];
        obstacle3 = obstacle3BiomeList[biomeID];

    }
    void CreateTileset()
    //Create a list of the different type of tiles 
    { 
        tileList = new List<TileBase>();
        tileList.Add(water);
        int grass_multiplier = 20;
        for(int i = 1;i < grass_multiplier;i++){
            tileList.Add(grass);
        }
    }


    void CreateObstacleList()
    //Create a list of the different type of obstacles 
    { 
        obstacleList = new List<TileBase>();
        obstacleList.Add(obstacle1);
        obstacleList.Add(obstacle2);
        obstacleList.Add(obstacle3);
    }

    bool isInCleanZone(int x,int y){
        return (((x-mapCenterWidth <= radiusOstacleFreeZone) 
            && (x-mapCenterWidth >= -radiusOstacleFreeZone))
            &&((y-mapCenterHeight <= radiusOstacleFreeZone) 
            &&( y-mapCenterHeight >= -radiusOstacleFreeZone)));
    }
    bool canPutObstacleHere(int x, int y){
        return (!tileMapWater.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0))
        && !tileMapWater.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight+1,0))
        && !tileMapWater.HasTile(new Vector3Int(x-mapCenterWidth+1,y-mapCenterHeight,0))
        && !tileMapWater.HasTile(new Vector3Int(x-mapCenterWidth-1,y-mapCenterHeight,0))
        && !tileMapWater.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight-1,0))
        && (x<(mapWidth - 2)  )
        && (x > 1)
        && (y < (mapHeight-2))
        && (y > 1 )
        );
    }
    void GenerateMap(){
        tileMapGround.ClearAllTiles();
        tileMapObstacles.ClearAllTiles();
        tileMapWater.ClearAllTiles();
        mapCenterWidth =(int)Math.Round((float)mapWidth/2);
        mapCenterHeight =(int)Math.Round((float)mapHeight/2);

        for(int x = 0; x < mapWidth; x++)
        {
            for(int y = 0; y < mapHeight; y++)
            {
                if((!tileMapGround.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0)))){
                    int tile_id = GetIdFromPerlinMap(x, y);
                    if(isInCleanZone(x,y)){
                        tile_id=1;
                    }
                    TileBase current_tile = tileList[tile_id];
                    tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0),current_tile); 
                    if(tile_id==0){
                        tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0),current_tile);
                        ChangeWaterShape(x,y); //Agrandis le point d'eau
                    }
                    else if(!isInCleanZone(x,y)){
                        int obstacleId = GetIdFromPerlinObstacle(x, y);
                        if(obstacleId<obstacleList.Count){
                            TileBase current_obstacle = obstacleList[obstacleId];
                            //if((!tileMapWater.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0)))){
                            //if((tileMapGround.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0)))&& !tileMapWater.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0))){
                            if (canPutObstacleHere(x,y)){

                                tileMapObstacles.SetTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0),current_obstacle);
                            }
                            else{
                                Debug.Log("Maps obstacle position : ");
                                Debug.Log("Maps : " + (x));
                                Debug.Log("Maps : " + (y));
                            }
                        }
                    }
                }
            }
        }
    }

    int GetIdFromPerlinMap(int x,int y){
        seedMap = UnityEngine.Random.Range(0,1000);
        magnification=4.0f;
        float raw_perlin = Mathf.PerlinNoise(
            (x - seedMap) / magnification,
            (y - seedMap) / magnification
        );
        float clamp_perlin = Mathf.Clamp01(raw_perlin);
        float scaled_perlin = clamp_perlin * (tileList.Count);
        if(scaled_perlin == (tileList.Count))
        {
            scaled_perlin = (tileList.Count - 1);
        }
        return Mathf.FloorToInt(scaled_perlin);
    }
    
    void GenerateWallsandDecorativeWater(){

        int nb_couche_eau =20;

        for(int i=0; i < mapWidth+(nb_couche_eau*2)-2; i++){
            for(int j = 0; j < mapHeight+(nb_couche_eau*2)-2;j++){
                tileMapDecorativeWater.SetTile(new Vector3Int(i-mapCenterWidth-nb_couche_eau+1,j-mapCenterHeight-nb_couche_eau+1,0),water);
            }
        }
        for (int i=0;i<nb_couche_eau;i++){ //Nombre de couche d'eau sur les cotés et au dessus de la map
            for(int x = 0; x < mapWidth+(nb_couche_eau*2)-2; x++){ //Ajout d'une couche d'eau en haut et en bas de la map
                tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth-nb_couche_eau+1,mapCenterHeight+i-1,0),water);
                tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth-nb_couche_eau+1,-mapCenterHeight-i,0),water);

            }

            for(int y = 0; y < mapHeight; y++){ //Ajout d'une couche d'eau sur les cotés de la map

                tileMapWater.SetTile(new Vector3Int(mapCenterWidth+i-1,y-mapCenterHeight-1,0),water);
                tileMapWater.SetTile(new Vector3Int(-mapCenterWidth-i,y-mapCenterHeight-1,0),water);
            }
        }
        for(int x = 0; x < mapWidth+(nb_couche_eau*2); x++){ //Ajout de murs invisibles
                tileMapInvisibleWalls.SetTile(new Vector3Int(x-mapCenterWidth-nb_couche_eau,mapCenterHeight+nb_couche_eau-1,0),grass);
                tileMapInvisibleWalls.SetTile(new Vector3Int(x-mapCenterWidth-nb_couche_eau,-mapCenterHeight-nb_couche_eau,0),grass);
            }
        for(int y = 0; y < mapHeight+(nb_couche_eau*2); y++){ //Ajout de murs invisibles
                tileMapInvisibleWalls.SetTile(new Vector3Int(mapCenterWidth+nb_couche_eau-1,y-mapCenterHeight-nb_couche_eau,0),grass);
                tileMapInvisibleWalls.SetTile(new Vector3Int(-mapCenterWidth-nb_couche_eau,y-mapCenterHeight-nb_couche_eau,0),grass);
            }

        /*
        for(int x = 0; x < mapWidth+(nb_couche_eau)*2-4; x++){ //Ajout d'une couche d'eau en haut et en bas de la map
            tileMapInvisibleWalls.SetTile(new Vector3Int(x-mapCenterWidth+nb_couche_eau+1,mapCenterHeight,0),grass); //en haut, y au bon endroit
            tileMapInvisibleWalls.SetTile(new Vector3Int(x-mapCenterWidth+nb_couche_eau+1,-mapCenterHeight-nb_couche_eau-2,0),grass); //en bas, y au bon endroit

        }
        for(int y = 0; y < mapHeight+nb_couche_eau+2; y++){ //Ajout d'une couche d'eau sur les cotés de la map
            tileMapInvisibleWalls.SetTile(new Vector3Int(mapCenterWidth+nb_couche_eau+nb_couche_eau+1,y-mapCenterHeight-nb_couche_eau-1,0),grass);// à droite, x au bon endroit
            tileMapInvisibleWalls.SetTile(new Vector3Int(-mapCenterWidth+nb_couche_eau,y-mapCenterHeight-nb_couche_eau-1,0),grass);//à gauche, x au bon endroit
        }
        */

    }

    int GetIdFromPerlinObstacle(int x,int y){
        seedObstacle = UnityEngine.Random.Range(0,1000);
        magnification=4.0f;
        int emptyTileMultiplier = 20;

        float raw_perlin = Mathf.PerlinNoise(
            (x - seedObstacle) / magnification,
            (y - seedObstacle) / magnification
        );

        float clamp_perlin = Mathf.Clamp01(raw_perlin);
        float scaled_perlin = clamp_perlin * (obstacleList.Count+emptyTileMultiplier);
        if(scaled_perlin == (tileList.Count+emptyTileMultiplier))
        {
            scaled_perlin = (tileList.Count+emptyTileMultiplier - 1);
        }

        return Mathf.FloorToInt(scaled_perlin);
    }
    

    void ChangeWaterShape(int x,int y){
        TileBase current_tile = water;
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y-mapCenterHeight,0),grass);
        tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth,y+1-mapCenterHeight,0),grass);
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y+1-mapCenterHeight,0),grass);
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y-1-mapCenterHeight,0),grass);

        tileMapWater.SetTile(new Vector3Int(x+1-mapCenterWidth,y-mapCenterHeight,0),current_tile);
        tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        tileMapWater.SetTile(new Vector3Int(x+1-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        tileMapWater.SetTile(new Vector3Int(x+1-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);


        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y-mapCenterHeight,0),grass);            
            tileMapWater.SetTile(new Vector3Int(x-1-mapCenterWidth,y-mapCenterHeight,0),current_tile);
            
        }
        
        if((!tileMapObstacles.HasTile(new Vector3Int(x-mapCenterWidth,y-1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth,y-1-mapCenterHeight,0),grass);
            tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);

            
        }

        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y+1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y+1-mapCenterHeight,0),grass);
            tileMapWater.SetTile(new Vector3Int(x-1-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);

        }

        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y-1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y-1-mapCenterHeight,0),grass);
            tileMapWater.SetTile(new Vector3Int(x-1-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);

        }
    }
}