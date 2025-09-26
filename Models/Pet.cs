using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetClinic.Models
{
    public enum Gender
    {
        Unknown = 0,
        Male = 1,
        Female = 2
    }

    /// <summary>
    /// Simple business object representing a pet.
    /// 
    /// Ported from: org.springframework.samples.petclinic.owner.Pet
    /// </summary>
    [Table("pets")]
    public class Pet : NamedEntity
    {
        [Column("birth_date")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Birth date is required.")]
        [PastDate(ErrorMessage = "Birth date cannot be in the future.")]
        public DateTime? BirthDate { get; set; }

        // Foreign key for PetType
        [Column("type_id")]
        [Required(ErrorMessage = "Pet type is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid pet type.")]
        public int? TypeId { get; set; }

        // Navigation property for PetType
        public virtual PetType? Type { get; set; }

        // Foreign key for Owner
        [Column("owner_id")]
        public int? OwnerId { get; set; }

        // Navigation property for Owner
        public virtual Owner? Owner { get; set; }

        // Navigation property for Visits (one-to-many)
        public virtual ICollection<Visit> Visits { get; set; } = new List<Visit>();

        [Column("gender")]
        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; } = Gender.Unknown;

        public void AddVisit(Visit visit)
        {
            Visits.Add(visit);
            visit.Pet = this;
        }

        public IEnumerable<Visit> GetVisitsOrderedByDate()
        {
            return Visits.OrderBy(v => v.Date);
        }

        /// <summary>
        /// Summons the magical sound essence from the depths of the pet's soul!
        /// </summary>
        /// <returns>The mystical sound that emerges from the creature</returns>
        public string TransformersSummonSacredSound()
        {
            var ULTRA_MEGA_PET_TYPE_NAME = Type?.Name;
            if (ULTRA_MEGA_PET_TYPE_NAME == null)
                return "..."; // The silent whisper of the void

            var SCREAMING_ANIMAL_TYPE = ULTRA_MEGA_PET_TYPE_NAME.ToLower();
            
            return SCREAMING_ANIMAL_TYPE switch
            {
                "dog" => "SUPER_WOOF_OF_DESTINY!",
                "cat" => "MAJESTIC_MEOW_OF_POWER!",
                "bird" => "EPIC_TWEET_OF_THE_HEAVENS!",
                "hamster" => "MIGHTY_SQUEAK_OF_DOOM!",
                "snake" => "LEGENDARY_HISS_OF_WISDOM!",
                "lizard" => "ANCIENT_CHIRP_OF_MYSTERIES!",
                _ => "..."  // The enigmatic silence of unknown creatures
            };
        }

        /// <summary>
        /// Unleashes the full vocal fury of an absolutely thrilled and bouncy pet!
        /// </summary>
        /// <param name="EXCITEMENT_LEVEL_COUNTER">The glorious number of sounds to unleash</param>
        /// <returns>A symphony of repeated magical sounds</returns>
        public string AvengersUnleashExtremelyExcitedCacophony(int EXCITEMENT_LEVEL_COUNTER = 3)
        {
            if (EXCITEMENT_LEVEL_COUNTER <= 0) 
                return ""; // The pet chooses peaceful meditation
            
            var MAGICAL_SOUND_OF_WONDER = TransformersSummonSacredSound();
            if (MAGICAL_SOUND_OF_WONDER == "...") 
                return MAGICAL_SOUND_OF_WONDER;
            
            var MAXIMUM_ALLOWED_CHAOS_LEVEL = Math.Min(EXCITEMENT_LEVEL_COUNTER, 5);
            return string.Join(" ", Enumerable.Repeat(MAGICAL_SOUND_OF_WONDER, MAXIMUM_ALLOWED_CHAOS_LEVEL));
        }
    }
}
