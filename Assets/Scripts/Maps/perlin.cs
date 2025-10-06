using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using System;
public class perlin : MonoBehaviour
{
    Dictionary<int, TileBase> tileList;
    Dictionary<int, TileBase> obstacleList;

    public TileBase water;
    public TileBase grass;
    public TileBase obstacle1;
    public TileBase obstacle2;
    public TileBase obstacle3;

    //public TileBase plateform;
    public Tilemap tileMapGround;
    public Tilemap tileMapObstacles;

    int mapWidth =40;
    int mapHeight = 20;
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
    }

    void CreateTileset()
    { 
        tileList = new Dictionary<int, TileBase>();
        tileList.Add(0, water);
        int grass_multiplier = 20;
        for(int i = 1;i < grass_multiplier;i++){
            tileList.Add(i, grass);
        }
    }


    void CreateObstacleList()
    { 
        obstacleList = new Dictionary<int, TileBase>();
        obstacleList.Add(0,obstacle1);
        obstacleList.Add(1,obstacle2);
        obstacleList.Add(2,obstacle3);
        /*tileList.Add(0, water);
        int grass_multiplier = 20;
        for(int i = 1;i < grass_multiplier;i++){
            tileList.Add(i, grass);
        }*/
    }

    void GenerateMap()
    {
        tileMapGround.ClearAllTiles();
        mapCenterWidth =(int)Math.Round((float)mapWidth/2);
        mapCenterHeight =(int)Math.Round((float)mapHeight/2);

        for(int x = 0; x < mapWidth; x++)
        {
            for(int y = 0; y < mapHeight; y++)
            {
                int debug_x = x-mapCenterWidth;
                int debug_y= y-mapCenterWidth;
                if(!tileMapGround.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0))){
                    int tile_id = GetIdFromPerlinMap(x, y);
                    TileBase current_tile = tileList[tile_id];
                    tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0),current_tile);
                    if(tile_id==0){
                        ChangeWaterShape(x,y); //Agrandis le point d'eau
                    }
                    else{
                        int obstacleId = GetIdFromPerlinObstacle(x, y);
                        if(obstacleId<obstacleList.Count){
                            TileBase current_obstacle = obstacleList[obstacleId];
                            if((!tileMapObstacles.HasTile(new Vector3Int(x-mapCenterWidth,y-mapCenterHeight,0)))){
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
        int nb_couche_eau =5;
        for (int i=0;i<nb_couche_eau;i++){ //Nombre de couche d'eau sur les cotés et au dessus de la map
            for(int x = 0; x < mapWidth+(nb_couche_eau*2); x++){ //Ajout d'une couche d'eau en haut et en bas de la map
                tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth-nb_couche_eau,mapCenterHeight+i,0),water);
                tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth-nb_couche_eau,-1-mapCenterHeight-i,0),water);
            }
            for(int y = 0; y < mapHeight; y++){ //Ajout d'une couche d'eau sur les cotés de la map
                tileMapGround.SetTile(new Vector3Int(mapCenterWidth+i,y-mapCenterHeight,0),water);
                tileMapGround.SetTile(new Vector3Int(-1-mapCenterWidth-i,y-mapCenterHeight,0),water);
            }
        }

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
        Debug.Log("Clamp " +  Mathf.FloorToInt(clamp_perlin));
        float scaled_perlin = clamp_perlin * (obstacleList.Count+emptyTileMultiplier);
        Debug.Log("scaled"  + Mathf.FloorToInt(scaled_perlin));
        if(scaled_perlin == (tileList.Count+emptyTileMultiplier))
        {
            scaled_perlin = (tileList.Count+emptyTileMultiplier - 1);
        }
        Debug.Log("scaled controled "  + Mathf.FloorToInt(scaled_perlin));

        return Mathf.FloorToInt(scaled_perlin);
        }

    

    void ChangeWaterShape(int x,int y){
        TileBase current_tile = water;
        //ajouter une condition pour vérifier que y'a pas déjà un obstacle quand on rajoute une eau en dessous ou à gauche( parce que ça fais y du bas en haut)
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y-mapCenterHeight,0),current_tile);
        tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        tileMapGround.SetTile(new Vector3Int(x+1-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);

        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y-mapCenterHeight,0),current_tile);
        }
        
        if((!tileMapObstacles.HasTile(new Vector3Int(x-mapCenterWidth,y-1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);
        }

        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y+1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y+1-mapCenterHeight,0),current_tile);
        }

        if((!tileMapObstacles.HasTile(new Vector3Int(x-1-mapCenterWidth,y-1-mapCenterHeight,0)))){
            tileMapGround.SetTile(new Vector3Int(x-1-mapCenterWidth,y-1-mapCenterHeight,0),current_tile);
        }
        }
    }

