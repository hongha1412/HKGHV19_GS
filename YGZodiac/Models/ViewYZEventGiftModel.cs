using System;
using System.Collections.Generic;

namespace YulgangServer.RxjhServer.YGZodiac.Models
{
    public class ViewYZEventGiftModel
    {
        public string ID { get; set; }

        public string Name { get; set; }

        public int? Type { get; set; }

        public DateTime? BeginDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool? Status { get; set; }

        public string Description { get; set; }

        public int? MaxPoint { get; set; }

        public int? EventType { get; set; }

        public int? CondLevelBegin { get; set; }
        public int? CondLevelEnd { get; set; }

        public int? CondIDItem { get; set; }
        //public List<YZ_EvRankPoint> ListRankPoint { get; set; }

        //public List<YZ_EvGiftPoint> ListGiftPoint { get; set; }
    }
}
