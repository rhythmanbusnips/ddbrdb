// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using System;
using System.Diagnostics;

namespace CAIME.Models
{
    [DebuggerDisplay("Key = {Key}, CampaignName = {CampaignName}, MoveCost = {MoveCost}")]
    public class DBRoad
    {
        public string   Key;
        public string   CampaignName;
        public float    Threshold;
        public uint     MoveCost;
    }
}
