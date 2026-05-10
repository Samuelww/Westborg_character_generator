namespace Westborg_character_generator.Data
{
    public class Character
    {
        public string? Name { get; set; }

        public int Strenght { get; set; }

        public int Agility { get; set; }

        public int Presence { get; set; }
        
        public int Toughness { get; set; }

        public int MaxHp {  get; set; }

        public int CurrentHp { get; set; }



        public Archetype? Archetype { get; set; }

        public int Chips { get; set; }

        public string? Features { get; set; }

        public string? Rituals { get; set; }



        public int Money { get; set; }

        public Weapon? Weapon { get; set; }

        public Clothes? Clothes { get; set; }

        public string? Hat { get; set; }

        public string? Equipment { get; set; }
    }
}
