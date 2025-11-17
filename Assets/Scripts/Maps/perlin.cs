using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using System;
public class perlin : MonoBehaviour{
    Dictionary<int, TileBase> tileList;
    Dictionary<int, TileBase> obstacleList;

    public TileBase water;
    public TileBase grass;
    public TileBase obstacle1;
    public TileBase obstacle2;
    public TileBase obstacle3;

    public Tilemap tileMapGround;
    public Tilemap tileMapObstacles;
    public Tilemap tileMapWater;

    int mapWidth =40;
    int mapHeight = 20;
    int radiusOstacleFreeZone = 5; //rayon de la zone au centre de la map qui ne contiendra pas d'obstacle
    int mapCenterWidth;
    int mapCenterHeight;

    int seedMap;
    int seedObstacle;

    float magnification;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateTileset();
        CreateObstacleList();
        GenerateMap();
        GenerateWalls();

        tileMapObstacles.GetComponent<TilemapCollider2D>().enabled = false;
        tileMapObstacles.GetComponent<TilemapCollider2D>().enabled = true;

        AstarPath.active.Scan();
    }

    void CreateTileset()
    //Create a list of the different type of tiles 
    { 
        tileList = new Dictionary<int, TileBase>();
        tileList.Add(0, water);
        int grass_multiplier = 20;
        for(int i = 1;i < grass_multiplier;i++){
            tileList.Add(i, grass);
        }
    }


    void CreateObstacleList()
    //Create a list of the different type of obstacles 
    { 
        obstacleList = new Dictionary<int, TileBase>();
        obstacleList.Add(0,obstacle1);
        obstacleList.Add(1,obstacle2);
        obstacleList.Add(2,obstacle3);
    }

    bool isInCleanZone(int x,int y){
        return (((x-mapCenterWidth <= radiusOstacleFreeZone) 
            && (x-mapCenterWidth >= -radiusOstacleFreeZone))
            &&((y-mapCenterHeight <= radiusOstacleFreeZone) 
            &&( y-mapCenterHeight >= -radiusOstacleFreeZone)));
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
                            if((!tileMapWater.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0)))){
                                tileMapObstacles.SetTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0),current_obstacle);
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
    
    void GenerateWalls(){
        int nb_couche_eau =10;
        for (int i=0;i<nb_couche_eau;i++){ //Nombre de couche d'eau sur les cotés et au dessus de la map
            for(int x = 0; x < mapWidth+(nb_couche_eau*2); x++){ //Ajout d'une couche d'eau en haut et en bas de la map
                tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth-nb_couche_eau,mapCenterHeight+i,0),water);
                tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth-nb_couche_eau,-1-mapCenterHeight-i,0),water);
            }
            for(int y = 0; y < mapHeight; y++){ //Ajout d'une couche d'eau sur les cotés de la map
                tileMapWater.SetTile(new Vector3Int(mapCenterWidth+i,y-mapCenterHeight,0),water);
                tileMapWater.SetTile(new Vector3Int(-1-mapCenterWidth-i,y-mapCenterHeight,0),water);
            }
        }

    }

    int GetIdFromPerlinObstacle(int x,int y){
        seedObstacle = UnityEngine.Random.Range(0,1000);
        magnification=4.0f;
        int emptyTileMultiplier = 40;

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
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y-mapCenterHeight,0),current_tile);
        tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);

        tileMapWater.SetTile(new Vector3Int(x+1-mapCenterWidth,y-mapCenterHeight,0),current_tile);
        tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        tileMapWater.SetTile(new Vector3Int(x+1-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        tileMapWater.SetTile(new Vector3Int(x+1-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);


        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y-mapCenterHeight,0),current_tile);            
            tileMapWater.SetTile(new Vector3Int(x-1-mapCenterWidth,y-mapCenterHeight,0),current_tile);
            
        }
        
        if((!tileMapObstacles.HasTile(new Vector3Int(x-mapCenterWidth,y-1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);
            tileMapWater.SetTile(new Vector3Int(x-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);

            
        }

        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y+1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
            tileMapWater.SetTile(new Vector3Int(x-1-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);

        }

        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y-1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);
            tileMapWater.SetTile(new Vector3Int(x-1-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);

        }
    }
}