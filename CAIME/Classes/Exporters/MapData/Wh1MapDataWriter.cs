// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using EsfLibrary;

namespace CAIME.Exporters
{
    /// <summary>
    /// Builds a Warhammer map_data.esf: Pharaoh's file (<see cref="PharaohMapDataWriter"/>) with
    /// Attila's hex radius rounding and string hash. See FileFormatDefinitions/map_data_esf.md.
    /// </summary>
    public static class Wh1MapDataWriter
    {
        public static byte[] Write(MapHexFile map, MapDataTheatre theatre, uint timestamp)
        {
            return PharaohMapDataWriter.Write(map, theatre, timestamp, MapDataRadiusRounding.PerColumnAndAHalf, CaHashMap.Warhammer);
        }
    }
}
