using System.Runtime.Serialization;

namespace лаба3.Core.Models
{
    [DataContract]
    public enum Side
    {
        [EnumMember]
        Player1 = 0,
        
        [EnumMember]
        Player2 = 1
    }
}

