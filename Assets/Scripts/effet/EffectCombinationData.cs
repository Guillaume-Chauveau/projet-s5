using System;
using System.Collections.Generic;
//Guillaume Chauveau
[System.Serializable]
public class EffectCombinationData
{
    public List<Combination> combinations = new List<Combination>();

    [System.Serializable]
    public class Combination
    {
        public List<string> inputs = new List<string>();
        public string result;
    }
}
