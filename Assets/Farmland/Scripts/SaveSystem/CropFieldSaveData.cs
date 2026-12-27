using System;
using System.Collections.Generic;

[Serializable]
public class CropFieldSaveData
{
    public string fieldID;
    public CropFieldState fieldState;
    public int tilesSown;
    public int tilesWatered;
    public int tilesHarvest;
    public List<int> tileStates = new List<int>();

    public CropFieldSaveData() { }
}
