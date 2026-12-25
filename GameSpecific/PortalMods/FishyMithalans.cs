using LiveSplit.SourceSplit.Utilities;
using LiveSplit.SourceSplit.GameHandling;
using System.IO;


namespace LiveSplit.SourceSplit.GameSpecific.PortalMods
{
    class FishyMithalans : PortalBase
    {
        public FishyMithalans() : base()
        {
            this.AddFirstMap("naija_levels");
            this.AddLastMap("naija_levels");

            StartOnFirstLoadMaps.AddRange(FirstMaps);
            WhenCameraSwitchesFromPlayer(ActionType.AutoEnd, "eyes_end_14");
        }
    }
}
