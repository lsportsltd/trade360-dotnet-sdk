using System;
using System.Text.Json.Serialization;
using Trade360SDK.Common.Entities.Enums;

namespace Trade360SDK.Common.Entities.Markets
{
    public class Bet : BaseBet
    {
        public string? ProviderBetId { get; set; }
        
        public float? CalculatedMargin { get; set; }

        /// <summary>
        /// The probability that the bet is settled as a push (stake returned).
        /// <c>null</c> when the message leaves the field out, because it does not apply
        /// or the value is not available. A real zero is <c>0</c>.
        /// If a newer market update for the same bet has <c>null</c> here,
        /// any earlier value no longer applies. Clear that field in your stored bet.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? PushProbability { get; set; }

        /// <summary>
        /// The probability that the bet is settled as a half win.
        /// <c>null</c> when the message leaves the field out, because it does not apply
        /// or the value is not available. A real zero is <c>0</c>.
        /// If a newer market update for the same bet has <c>null</c> here,
        /// any earlier value no longer applies. Clear that field in your stored bet.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? HalfWinProbability { get; set; }

        /// <summary>
        /// The probability that the bet is settled as a half loss.
        /// <c>null</c> when the message leaves the field out, because it does not apply
        /// or the value is not available. A real zero is <c>0</c>.
        /// If a newer market update for the same bet has <c>null</c> here,
        /// any earlier value no longer applies. Clear that field in your stored bet.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? HalfLossProbability { get; set; }
    }
}
